using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000266 RID: 614
	[Serializable]
	public class TPhieuNhapxuatthuocChitietCollection : ActiveList<TPhieuNhapxuatthuocChitiet, TPhieuNhapxuatthuocChitietCollection>
	{
		// Token: 0x06004BF9 RID: 19449 RVA: 0x0012FD34 File Offset: 0x0012DF34
		public TPhieuNhapxuatthuocChitietCollection Filter()
		{
			for (int i = base.Count - 1; i > -1; i--)
			{
				TPhieuNhapxuatthuocChitiet tphieuNhapxuatthuocChitiet = base[i];
				foreach (Where where in this.wheres)
				{
					bool flag = false;
					PropertyInfo property = tphieuNhapxuatthuocChitiet.GetType().GetProperty(where.ColumnName);
					if (property.CanRead)
					{
						object value = property.GetValue(tphieuNhapxuatthuocChitiet, null);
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
						base.Remove(tphieuNhapxuatthuocChitiet);
						break;
					}
				}
			}
			return this;
		}
	}
}
