using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020001AA RID: 426
	[Serializable]
	public class QheDichvuMauketquaCollection : ActiveList<QheDichvuMauketqua, QheDichvuMauketquaCollection>
	{
		// Token: 0x060038CC RID: 14540 RVA: 0x000D6E48 File Offset: 0x000D5048
		public QheDichvuMauketquaCollection Filter()
		{
			for (int i = base.Count - 1; i > -1; i--)
			{
				QheDichvuMauketqua qheDichvuMauketqua = base[i];
				foreach (Where where in this.wheres)
				{
					bool flag = false;
					PropertyInfo property = qheDichvuMauketqua.GetType().GetProperty(where.ColumnName);
					if (property.CanRead)
					{
						object value = property.GetValue(qheDichvuMauketqua, null);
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
						base.Remove(qheDichvuMauketqua);
						break;
					}
				}
			}
			return this;
		}
	}
}
