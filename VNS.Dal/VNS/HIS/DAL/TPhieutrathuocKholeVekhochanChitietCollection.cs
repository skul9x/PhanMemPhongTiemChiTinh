using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020001DA RID: 474
	[Serializable]
	public class TPhieutrathuocKholeVekhochanChitietCollection : ActiveList<TPhieutrathuocKholeVekhochanChitiet, TPhieutrathuocKholeVekhochanChitietCollection>
	{
		// Token: 0x060037EF RID: 14319 RVA: 0x000D956C File Offset: 0x000D776C
		public TPhieutrathuocKholeVekhochanChitietCollection Filter()
		{
			for (int i = base.Count - 1; i > -1; i--)
			{
				TPhieutrathuocKholeVekhochanChitiet tphieutrathuocKholeVekhochanChitiet = base[i];
				foreach (Where where in this.wheres)
				{
					bool flag = false;
					PropertyInfo property = tphieutrathuocKholeVekhochanChitiet.GetType().GetProperty(where.ColumnName);
					if (property.CanRead)
					{
						object value = property.GetValue(tphieutrathuocKholeVekhochanChitiet, null);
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
						base.Remove(tphieutrathuocKholeVekhochanChitiet);
						break;
					}
				}
			}
			return this;
		}
	}
}
