using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020001FB RID: 507
	[Serializable]
	public class TThuocThuaCollection : ActiveList<TThuocThua, TThuocThuaCollection>
	{
		// Token: 0x06003C01 RID: 15361 RVA: 0x000E84F0 File Offset: 0x000E66F0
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
