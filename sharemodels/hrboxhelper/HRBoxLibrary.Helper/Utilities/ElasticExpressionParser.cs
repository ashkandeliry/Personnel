using Nest;
using System.Linq.Expressions;

public static class ElasticExpressionParser
{
    public static QueryContainer BuildQuery<T>(Expression<Func<T, bool>> expr) where T : class
    {
        if (expr == null)
        {
            var defaultQ = new QueryContainerDescriptor<T>();
            return defaultQ.MatchAll();
        }

        var qDescriptor = new QueryContainerDescriptor<T>();
        return Visit(expr.Body, qDescriptor);
    }

    private static QueryContainer Visit<T>(Expression exp, QueryContainerDescriptor<T> q) where T : class
    {
        if (exp is BinaryExpression be)
        {
            switch (be.NodeType)
            {
                case ExpressionType.AndAlso:
                    return Visit(be.Left, q) && Visit(be.Right, q);
                case ExpressionType.OrElse:
                    return Visit(be.Left, q) || Visit(be.Right, q);
                case ExpressionType.Equal:
                    return Term(be.Left, be.Right, q);
                case ExpressionType.NotEqual:
                    return !Term(be.Left, be.Right, q);
                case ExpressionType.GreaterThan:
                    return Range(be.Left, be.Right, q, RangeType.Gt);
                case ExpressionType.LessThan:
                    return Range(be.Left, be.Right, q, RangeType.Lt);
                case ExpressionType.GreaterThanOrEqual:
                    return Range(be.Left, be.Right, q, RangeType.Gte);
                case ExpressionType.LessThanOrEqual:
                    return Range(be.Left, be.Right, q, RangeType.Lte);
            }
        }

        if (exp is MethodCallExpression mce)
        {
            return MethodCall(mce, q);
        }

        throw new NotSupportedException($"Expression {exp.NodeType} not supported.");
    }

    private static QueryContainer Term<T>(Expression left, Expression right, QueryContainerDescriptor<T> q) where T : class
    {
        var member = left as MemberExpression ?? throw new NotSupportedException("Left expression must be MemberExpression");
        var value = Expression.Lambda(right).Compile().DynamicInvoke();
        return q.Term(t => t.Field(member.Member.Name).Value(value));
    }

    private enum RangeType { Gt, Lt, Gte, Lte }

    private static QueryContainer Range<T>(Expression left, Expression right, QueryContainerDescriptor<T> q, RangeType type) where T : class
    {
        var member = left as MemberExpression ?? throw new NotSupportedException("Left expression must be MemberExpression");
        var value = Expression.Lambda(right).Compile().DynamicInvoke();

        return type switch
        {
            RangeType.Gt => q.Range(r => r.Field(member.Member.Name).GreaterThan((double?)value)),
            RangeType.Gte => q.Range(r => r.Field(member.Member.Name).GreaterThanOrEquals((double?)value)),
            RangeType.Lt => q.Range(r => r.Field(member.Member.Name).LessThan((double?)value)),
            RangeType.Lte => q.Range(r => r.Field(member.Member.Name).LessThanOrEquals((double?)value)),
            _ => throw new NotImplementedException()
        };
    }

    private static QueryContainer MethodCall<T>(MethodCallExpression mce, QueryContainerDescriptor<T> q) where T : class
    {
        if (mce.Method.Name == "Contains")
        {
            if (mce.Object is MemberExpression member)
            {
                var value = Expression.Lambda(mce.Arguments[0]).Compile().DynamicInvoke();
                return q.Wildcard(w => w.Field(member.Member.Name).Value($"*{value}*"));
            }
            else if (mce.Arguments.Count == 2) // static string.Contains
            {
                var memberExpr = mce.Arguments[1] as MemberExpression;
                var value = Expression.Lambda(mce.Arguments[0]).Compile().DynamicInvoke();
                return q.Wildcard(w => w.Field(memberExpr.Member.Name).Value($"*{value}*"));
            }
        }

        if (mce.Method.Name == "StartsWith")
        {
            var member = mce.Object as MemberExpression;
            var value = Expression.Lambda(mce.Arguments[0]).Compile().DynamicInvoke();
            return q.Prefix(p => p.Field(member.Member.Name).Value(value.ToString()));
        }

        if (mce.Method.Name == "EndsWith")
        {
            var member = mce.Object as MemberExpression;
            var value = Expression.Lambda(mce.Arguments[0]).Compile().DynamicInvoke();
            return q.Wildcard(w => w.Field(member.Member.Name).Value($"*{value}"));
        }

        throw new NotSupportedException($"Method {mce.Method.Name} not supported.");
    }
}