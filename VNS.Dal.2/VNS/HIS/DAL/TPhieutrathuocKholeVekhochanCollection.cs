using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200026B RID: 619
	[Serializable]
	public class TPhieutrathuocKholeVekhochanCollection : ActiveList<TPhieutrathuocKholeVekhochan, TPhieutrathuocKholeVekhochanCollection>
	{
		// Token: 0x06004C92 RID: 19602 RVA: 0x001323FC File Offset: 0x001305FC
		public TPhieutrathuocKholeVekhochanCollection Filter()
		{
			for (int i = base.Count - 1; i > -1; i--)
			{
				TPhieutrathuocKholeVekhochan tphieutrathuocKholeVekhochan = base[i];
				foreach (Where where in this.wheres)
				{
					bool flag = false;
					PropertyInfo property = tphieutrathuocKholeVekhochan.GetType().GetProperty(where.ColumnName);
					if (property.CanRead)
					{
						object value = property.GetValue(tphieutrathuocKholeVekhochan, null);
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
						base.Remove(tphieutrathuocKholeVekhochan);
						break;
					}
				}
			}
			return this;
		}
	}
}
