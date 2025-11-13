using HRBoxLibrary.Helper.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRBoxLibrary.Helper.Extensions
{
    public class objectExtentoin
    {
        public object _entity;
        public IRequestInfo _requestInfo;
        public objectExtentoin(object TEntity, IRequestInfo requestInfo)
        {
            _entity = TEntity;
            _requestInfo = requestInfo;
        }
        public bool HasProperty(object obj, string property)
        {
            return obj.GetType().GetProperty(property) != null;
        }



        public object EntityUpdater(ModifiersActions modifiersActions)
        {
            if (modifiersActions == ModifiersActions.Add)
            {
                if (HasProperty(_entity, "CreatedAt"))
                    _entity = SetValue(_entity, "CreatedAt", DateTime.Now);
                if (HasProperty(_entity, "CreatedBy"))
                    _entity = SetValue(_entity, "CreatedBy", _requestInfo.UserId);
            }
            if (modifiersActions == ModifiersActions.Update)
            {
                if (HasProperty(_entity, "UpdateAt"))
                    _entity = SetValue(_entity, "UpdateAt", DateTime.Now);
                if (HasProperty(_entity, "UpdateBy"))
                    _entity = SetValue(_entity, "UpdateBy", _requestInfo.UserId);
            }

            if (modifiersActions == ModifiersActions.Remove)
            {
                if (HasProperty(_entity, "DeleteAt"))
                    _entity = SetValue(_entity, "DeleteAt", DateTime.Now);
                if (HasProperty(_entity, "DeleteBy"))
                    _entity = SetValue(_entity, "DeleteBy", _requestInfo.UserId);
            }

            return _entity;
        }
        public object SetValue(object entity, string propertyName, object value)
        {
            var propertyInfo = entity.GetType().GetProperty(propertyName);

            if (propertyInfo is null)
                return entity;

            var type = Nullable.GetUnderlyingType(propertyInfo.PropertyType) ?? propertyInfo.PropertyType;

            var safeValue = (value == null) ? null : Convert.ChangeType(value, type);
            propertyInfo.SetValue(entity, safeValue, null);

            return entity;
        }


    }
}
