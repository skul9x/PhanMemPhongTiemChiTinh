using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000086 RID: 134
	[Serializable]
	public class DynamicFieldUserCustomSizeCollection : ActiveList<DynamicFieldUserCustomSize, DynamicFieldUserCustomSizeCollection>
	{
		// Token: 0x06000D43 RID: 3395 RVA: 0x0002C384 File Offset: 0x0002A584
		public DynamicFieldUserCustomSizeCollection Filter()
		{
			for (int i = base.Count - 1; i > -1; i--)
			{
				DynamicFieldUserCustomSize dynamicFieldUserCustomSize = base[i];
				foreach (Where where in this.wheres)
				{
					bool flag = false;
					PropertyInfo property = dynamicFieldUserCustomSize.GetType().GetProperty(where.ColumnName);
					if (property.CanRead)
					{
						object value = property.GetValue(dynamicFieldUserCustomSize, null);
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
						base.Remove(dynamicFieldUserCustomSize);
						break;
					}
				}
			}
			return this;
		}
	}
}
