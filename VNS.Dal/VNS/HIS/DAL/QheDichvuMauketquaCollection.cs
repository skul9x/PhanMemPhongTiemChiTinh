using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000122 RID: 290
	[Serializable]
	public class QheDichvuMauketquaCollection : ActiveList<QheDichvuMauketqua, QheDichvuMauketquaCollection>
	{
		// Token: 0x0600253E RID: 9534 RVA: 0x0008BF8C File Offset: 0x0008A18C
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
