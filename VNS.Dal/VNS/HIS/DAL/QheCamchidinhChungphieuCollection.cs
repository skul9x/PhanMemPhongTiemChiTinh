using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200011A RID: 282
	[Serializable]
	public class QheCamchidinhChungphieuCollection : ActiveList<QheCamchidinhChungphieu, QheCamchidinhChungphieuCollection>
	{
		// Token: 0x060024AC RID: 9388 RVA: 0x0008AA1C File Offset: 0x00088C1C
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
