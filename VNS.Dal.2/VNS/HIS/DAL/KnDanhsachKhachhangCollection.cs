using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200012A RID: 298
	[Serializable]
	public class KnDanhsachKhachhangCollection : ActiveList<KnDanhsachKhachhang, KnDanhsachKhachhangCollection>
	{
		// Token: 0x060028CE RID: 10446 RVA: 0x0009CA30 File Offset: 0x0009AC30
		public KnDanhsachKhachhangCollection Filter()
		{
			for (int i = base.Count - 1; i > -1; i--)
			{
				KnDanhsachKhachhang knDanhsachKhachhang = base[i];
				foreach (Where where in this.wheres)
				{
					bool flag = false;
					PropertyInfo property = knDanhsachKhachhang.GetType().GetProperty(where.ColumnName);
					if (property.CanRead)
					{
						object value = property.GetValue(knDanhsachKhachhang, null);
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
						base.Remove(knDanhsachKhachhang);
						break;
					}
				}
			}
			return this;
		}
	}
}
