using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000293 RID: 659
	[Serializable]
	public class TThuocThuaCollection : ActiveList<TThuocThua, TThuocThuaCollection>
	{
		// Token: 0x06005161 RID: 20833 RVA: 0x0014374C File Offset: 0x0014194C
		public TThuocThuaCollection Filter()
		{
			for (int i = base.Count - 1; i > -1; i--)
			{
				TThuocThua tthuocThua = base[i];
				foreach (Where where in this.wheres)
				{
					bool flag = false;
					PropertyInfo property = tthuocThua.GetType().GetProperty(where.ColumnName);
					if (property.CanRead)
					{
						object value = property.GetValue(tthuocThua, null);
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
						base.Remove(tthuocThua);
						break;
					}
				}
			}
			return this;
		}
	}
}
