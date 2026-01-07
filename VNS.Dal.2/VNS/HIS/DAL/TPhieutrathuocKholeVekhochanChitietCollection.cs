using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200026E RID: 622
	[Serializable]
	public class TPhieutrathuocKholeVekhochanChitietCollection : ActiveList<TPhieutrathuocKholeVekhochanChitiet, TPhieutrathuocKholeVekhochanChitietCollection>
	{
		// Token: 0x06004D04 RID: 19716 RVA: 0x00133C74 File Offset: 0x00131E74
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
