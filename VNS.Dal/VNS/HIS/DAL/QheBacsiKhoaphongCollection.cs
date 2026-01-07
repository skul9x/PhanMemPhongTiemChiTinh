using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000116 RID: 278
	[Serializable]
	public class QheBacsiKhoaphongCollection : ActiveList<QheBacsiKhoaphong, QheBacsiKhoaphongCollection>
	{
		// Token: 0x06002460 RID: 9312 RVA: 0x00089E44 File Offset: 0x00088044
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
