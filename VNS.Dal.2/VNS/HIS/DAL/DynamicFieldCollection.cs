using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000082 RID: 130
	[Serializable]
	public class DynamicFieldCollection : ActiveList<DynamicField, DynamicFieldCollection>
	{
		// Token: 0x06000CE6 RID: 3302 RVA: 0x0002B218 File Offset: 0x00029418
		public DynamicFieldCollection Filter()
		{
			for (int i = base.Count - 1; i > -1; i--)
			{
				DynamicField dynamicField = base[i];
				foreach (Where where in this.wheres)
				{
					bool flag = false;
					PropertyInfo property = dynamicField.GetType().GetProperty(where.ColumnName);
					if (property.CanRead)
					{
						object value = property.GetValue(dynamicField, null);
						Comparison comparison = where.Comparison;
						if (comparison == Comparison.Equals)
						{
							if (!value.Equals(where.ParameterValue))
							{
								flag = true;
							}
						}
					}
					if (flag)
					{
						base.Remove(dynamicField);
						break;
					}
				}
			}
			return this;
		}
	}
}
