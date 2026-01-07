using System;
using System.Collections.Generic;

namespace SubSonic
{
	// Token: 0x020000A5 RID: 165
	public class SqlQueryBridge
	{
		// Token: 0x060008F8 RID: 2296 RVA: 0x0002B1DC File Offset: 0x000293DC
		public static void AddLegacyWhereCollection(SqlQuery sqlQuery, List<Where> whereCollection)
		{
			if (whereCollection != null)
			{
				foreach (Where where in whereCollection)
				{
					ConstraintType condition;
					if (where.Condition == Where.WhereCondition.AND)
					{
						condition = ConstraintType.And;
					}
					else if (where.Condition == Where.WhereCondition.OR)
					{
						condition = ConstraintType.Or;
					}
					else
					{
						condition = ((!sqlQuery.HasWhere) ? ConstraintType.Where : ConstraintType.And);
					}
					Constraint constraint = new Constraint(condition, where.ColumnName);
					constraint.Comparison = where.Comparison;
					constraint.ParameterName = where.ParameterName;
					constraint.ParameterValue = where.ParameterValue;
					sqlQuery.Constraints.Add(constraint);
				}
			}
		}
	}
}
