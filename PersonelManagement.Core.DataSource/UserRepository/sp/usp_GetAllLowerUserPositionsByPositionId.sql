--string condition = "";
--             if (type >= 0)
--                 condition = " and type=" + type;
--             if (level >= 0)
--                 condition = " and level<" + level;
       
           WITH positionwith AS (
			SELECT a.*
				  FROM Position a
			WHERE Id = 2 and IsDeleted=0--{IsDeleted}
			UNION ALL
			SELECT a.*
			FROM Position a JOIN positionwith c ON a.ParentId = c.id and  c.IsDeleted=0--{IsDeleted} and a.IsDeleted={IsDeleted}
			) 
			select ud.* from UserPosition up inner join
users ud on ud.UserId=up.UserId where up.PositionId in 
 (select Id from positionwith where IsDeleted= 0 --{IsDeleted}
 )

 exec usp_GetAllLowerUserPositionsByPositionId @positionid=2