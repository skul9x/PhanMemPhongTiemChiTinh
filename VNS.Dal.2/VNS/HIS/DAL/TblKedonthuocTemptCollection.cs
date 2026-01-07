using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200023F RID: 575
	[Serializable]
	public class TblKedonthuocTemptCollection : ActiveList<TblKedonthuocTempt, TblKedonthuocTemptCollection>
	{
		// Token: 0x060047E0 RID: 18400 RVA: 0x0012284C File Offset: 0x00120A4C
		public TblKedonthuocTemptCollection Filter()
		{
			for (int i = base.Count - 1; i > -1; i--)
			{
				TblKedonthuocTempt tblKedonthuocTempt = base[i];
				foreach (Where where in this.wheres)
				{
					bool flag = false;
					PropertyInfo property = tblKedonthuocTempt.GetType().GetProperty(where.ColumnName);
					if (property.CanRead)
					{
						object value = property.GetValue(tblKedonthuocTempt, null);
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
						base.Remove(tblKedonthuocTempt);
						break;
					}
				}
			}
			return this;
		}
	}
}
