using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000283 RID: 643
	[Serializable]
	public class TThethuocCollection : ActiveList<TThethuoc, TThethuocCollection>
	{
		// Token: 0x06004F74 RID: 20340 RVA: 0x0013C8C8 File Offset: 0x0013AAC8
		public TThethuocCollection Filter()
		{
			for (int i = base.Count - 1; i > -1; i--)
			{
				TThethuoc tthethuoc = base[i];
				foreach (Where where in this.wheres)
				{
					bool flag = false;
					PropertyInfo property = tthethuoc.GetType().GetProperty(where.ColumnName);
					if (property.CanRead)
					{
						object value = property.GetValue(tthethuoc, null);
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
						base.Remove(tthethuoc);
						break;
					}
				}
			}
			return this;
		}
	}
}
