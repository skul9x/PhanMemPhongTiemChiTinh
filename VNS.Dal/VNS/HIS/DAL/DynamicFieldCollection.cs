using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200006A RID: 106
	[Serializable]
	public class DynamicFieldCollection : ActiveList<DynamicField, DynamicFieldCollection>
	{
		// Token: 0x06000A52 RID: 2642 RVA: 0x00023080 File Offset: 0x00021280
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
