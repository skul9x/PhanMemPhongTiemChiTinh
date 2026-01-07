using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200009E RID: 158
	[Serializable]
	public class KcbBaCaytranhthaiCollection : ActiveList<KcbBaCaytranhthai, KcbBaCaytranhthaiCollection>
	{
		// Token: 0x06000F76 RID: 3958 RVA: 0x00032D8C File Offset: 0x00030F8C
		public KcbBaCaytranhthaiCollection Filter()
		{
			for (int i = base.Count - 1; i > -1; i--)
			{
				KcbBaCaytranhthai kcbBaCaytranhthai = base[i];
				foreach (Where where in this.wheres)
				{
					bool flag = false;
					PropertyInfo property = kcbBaCaytranhthai.GetType().GetProperty(where.ColumnName);
					if (property.CanRead)
					{
						object value = property.GetValue(kcbBaCaytranhthai, null);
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
						base.Remove(kcbBaCaytranhthai);
						break;
					}
				}
			}
			return this;
		}
	}
}
