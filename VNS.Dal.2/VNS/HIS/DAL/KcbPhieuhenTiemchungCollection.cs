using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020000FE RID: 254
	[Serializable]
	public class KcbPhieuhenTiemchungCollection : ActiveList<KcbPhieuhenTiemchung, KcbPhieuhenTiemchungCollection>
	{
		// Token: 0x060022DC RID: 8924 RVA: 0x0008637C File Offset: 0x0008457C
		public KcbPhieuhenTiemchungCollection Filter()
		{
			for (int i = base.Count - 1; i > -1; i--)
			{
				KcbPhieuhenTiemchung kcbPhieuhenTiemchung = base[i];
				foreach (Where where in this.wheres)
				{
					bool flag = false;
					PropertyInfo property = kcbPhieuhenTiemchung.GetType().GetProperty(where.ColumnName);
					if (property.CanRead)
					{
						object value = property.GetValue(kcbPhieuhenTiemchung, null);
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
						base.Remove(kcbPhieuhenTiemchung);
						break;
					}
				}
			}
			return this;
		}
	}
}
