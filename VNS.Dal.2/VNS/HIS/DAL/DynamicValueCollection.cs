using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200008A RID: 138
	[Serializable]
	public class DynamicValueCollection : ActiveList<DynamicValue, DynamicValueCollection>
	{
		// Token: 0x06000D9B RID: 3483 RVA: 0x0002D34C File Offset: 0x0002B54C
		public DynamicValueCollection Filter()
		{
			for (int i = base.Count - 1; i > -1; i--)
			{
				DynamicValue dynamicValue = base[i];
				foreach (Where where in this.wheres)
				{
					bool flag = false;
					PropertyInfo property = dynamicValue.GetType().GetProperty(where.ColumnName);
					if (property.CanRead)
					{
						object value = property.GetValue(dynamicValue, null);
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
						base.Remove(dynamicValue);
						break;
					}
				}
			}
			return this;
		}
	}
}
