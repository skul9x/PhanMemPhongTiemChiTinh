using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200027F RID: 639
	[Serializable]
	public class TThanhphanKiemkeCollection : ActiveList<TThanhphanKiemke, TThanhphanKiemkeCollection>
	{
		// Token: 0x06004F29 RID: 20265 RVA: 0x0013BD74 File Offset: 0x00139F74
		public TThanhphanKiemkeCollection Filter()
		{
			for (int i = base.Count - 1; i > -1; i--)
			{
				TThanhphanKiemke tthanhphanKiemke = base[i];
				foreach (Where where in this.wheres)
				{
					bool flag = false;
					PropertyInfo property = tthanhphanKiemke.GetType().GetProperty(where.ColumnName);
					if (property.CanRead)
					{
						object value = property.GetValue(tthanhphanKiemke, null);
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
						base.Remove(tthanhphanKiemke);
						break;
					}
				}
			}
			return this;
		}
	}
}
