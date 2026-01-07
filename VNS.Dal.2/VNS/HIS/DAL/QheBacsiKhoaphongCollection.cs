using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200019E RID: 414
	[Serializable]
	public class QheBacsiKhoaphongCollection : ActiveList<QheBacsiKhoaphong, QheBacsiKhoaphongCollection>
	{
		// Token: 0x060037EE RID: 14318 RVA: 0x000D4D00 File Offset: 0x000D2F00
		public QheBacsiKhoaphongCollection Filter()
		{
			for (int i = base.Count - 1; i > -1; i--)
			{
				QheBacsiKhoaphong qheBacsiKhoaphong = base[i];
				foreach (Where where in this.wheres)
				{
					bool flag = false;
					PropertyInfo property = qheBacsiKhoaphong.GetType().GetProperty(where.ColumnName);
					if (property.CanRead)
					{
						object value = property.GetValue(qheBacsiKhoaphong, null);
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
						base.Remove(qheBacsiKhoaphong);
						break;
					}
				}
			}
			return this;
		}
	}
}
