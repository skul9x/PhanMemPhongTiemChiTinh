using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200009A RID: 154
	[Serializable]
	public class HoadonTrangthaiCollection : ActiveList<HoadonTrangthai, HoadonTrangthaiCollection>
	{
		// Token: 0x06000F2A RID: 3882 RVA: 0x000321E4 File Offset: 0x000303E4
		public HoadonTrangthaiCollection Filter()
		{
			for (int i = base.Count - 1; i > -1; i--)
			{
				HoadonTrangthai hoadonTrangthai = base[i];
				foreach (Where where in this.wheres)
				{
					bool flag = false;
					PropertyInfo property = hoadonTrangthai.GetType().GetProperty(where.ColumnName);
					if (property.CanRead)
					{
						object value = property.GetValue(hoadonTrangthai, null);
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
						base.Remove(hoadonTrangthai);
						break;
					}
				}
			}
			return this;
		}
	}
}
