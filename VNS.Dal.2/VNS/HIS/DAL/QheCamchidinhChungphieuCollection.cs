using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020001A2 RID: 418
	[Serializable]
	public class QheCamchidinhChungphieuCollection : ActiveList<QheCamchidinhChungphieu, QheCamchidinhChungphieuCollection>
	{
		// Token: 0x0600383A RID: 14394 RVA: 0x000D58D8 File Offset: 0x000D3AD8
		public QheCamchidinhChungphieuCollection Filter()
		{
			for (int i = base.Count - 1; i > -1; i--)
			{
				QheCamchidinhChungphieu qheCamchidinhChungphieu = base[i];
				foreach (Where where in this.wheres)
				{
					bool flag = false;
					PropertyInfo property = qheCamchidinhChungphieu.GetType().GetProperty(where.ColumnName);
					if (property.CanRead)
					{
						object value = property.GetValue(qheCamchidinhChungphieu, null);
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
						base.Remove(qheCamchidinhChungphieu);
						break;
					}
				}
			}
			return this;
		}
	}
}
