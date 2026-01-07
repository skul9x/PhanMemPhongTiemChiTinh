using System;

namespace System.Data.Common
{
	// Token: 0x020002DF RID: 735
	public abstract class DbColumn
	{
		// Token: 0x1700075D RID: 1885
		// (get) Token: 0x06002E09 RID: 11785 RVA: 0x001258C0 File Offset: 0x00124CC0
		// (set) Token: 0x06002E0A RID: 11786 RVA: 0x001258D4 File Offset: 0x00124CD4
		public bool? AllowDBNull { get; protected set; }

		// Token: 0x1700075E RID: 1886
		// (get) Token: 0x06002E0B RID: 11787 RVA: 0x001258E8 File Offset: 0x00124CE8
		// (set) Token: 0x06002E0C RID: 11788 RVA: 0x001258FC File Offset: 0x00124CFC
		public string BaseCatalogName { get; protected set; }

		// Token: 0x1700075F RID: 1887
		// (get) Token: 0x06002E0D RID: 11789 RVA: 0x00125910 File Offset: 0x00124D10
		// (set) Token: 0x06002E0E RID: 11790 RVA: 0x00125924 File Offset: 0x00124D24
		public string BaseColumnName { get; protected set; }

		// Token: 0x17000760 RID: 1888
		// (get) Token: 0x06002E0F RID: 11791 RVA: 0x00125938 File Offset: 0x00124D38
		// (set) Token: 0x06002E10 RID: 11792 RVA: 0x0012594C File Offset: 0x00124D4C
		public string BaseSchemaName { get; protected set; }

		// Token: 0x17000761 RID: 1889
		// (get) Token: 0x06002E11 RID: 11793 RVA: 0x00125960 File Offset: 0x00124D60
		// (set) Token: 0x06002E12 RID: 11794 RVA: 0x00125974 File Offset: 0x00124D74
		public string BaseServerName { get; protected set; }

		// Token: 0x17000762 RID: 1890
		// (get) Token: 0x06002E13 RID: 11795 RVA: 0x00125988 File Offset: 0x00124D88
		// (set) Token: 0x06002E14 RID: 11796 RVA: 0x0012599C File Offset: 0x00124D9C
		public string BaseTableName { get; protected set; }

		// Token: 0x17000763 RID: 1891
		// (get) Token: 0x06002E15 RID: 11797 RVA: 0x001259B0 File Offset: 0x00124DB0
		// (set) Token: 0x06002E16 RID: 11798 RVA: 0x001259C4 File Offset: 0x00124DC4
		public string ColumnName { get; protected set; }

		// Token: 0x17000764 RID: 1892
		// (get) Token: 0x06002E17 RID: 11799 RVA: 0x001259D8 File Offset: 0x00124DD8
		// (set) Token: 0x06002E18 RID: 11800 RVA: 0x001259EC File Offset: 0x00124DEC
		public int? ColumnOrdinal { get; protected set; }

		// Token: 0x17000765 RID: 1893
		// (get) Token: 0x06002E19 RID: 11801 RVA: 0x00125A00 File Offset: 0x00124E00
		// (set) Token: 0x06002E1A RID: 11802 RVA: 0x00125A14 File Offset: 0x00124E14
		public int? ColumnSize { get; protected set; }

		// Token: 0x17000766 RID: 1894
		// (get) Token: 0x06002E1B RID: 11803 RVA: 0x00125A28 File Offset: 0x00124E28
		// (set) Token: 0x06002E1C RID: 11804 RVA: 0x00125A3C File Offset: 0x00124E3C
		public bool? IsAliased { get; protected set; }

		// Token: 0x17000767 RID: 1895
		// (get) Token: 0x06002E1D RID: 11805 RVA: 0x00125A50 File Offset: 0x00124E50
		// (set) Token: 0x06002E1E RID: 11806 RVA: 0x00125A64 File Offset: 0x00124E64
		public bool? IsAutoIncrement { get; protected set; }

		// Token: 0x17000768 RID: 1896
		// (get) Token: 0x06002E1F RID: 11807 RVA: 0x00125A78 File Offset: 0x00124E78
		// (set) Token: 0x06002E20 RID: 11808 RVA: 0x00125A8C File Offset: 0x00124E8C
		public bool? IsExpression { get; protected set; }

		// Token: 0x17000769 RID: 1897
		// (get) Token: 0x06002E21 RID: 11809 RVA: 0x00125AA0 File Offset: 0x00124EA0
		// (set) Token: 0x06002E22 RID: 11810 RVA: 0x00125AB4 File Offset: 0x00124EB4
		public bool? IsHidden { get; protected set; }

		// Token: 0x1700076A RID: 1898
		// (get) Token: 0x06002E23 RID: 11811 RVA: 0x00125AC8 File Offset: 0x00124EC8
		// (set) Token: 0x06002E24 RID: 11812 RVA: 0x00125ADC File Offset: 0x00124EDC
		public bool? IsIdentity { get; protected set; }

		// Token: 0x1700076B RID: 1899
		// (get) Token: 0x06002E25 RID: 11813 RVA: 0x00125AF0 File Offset: 0x00124EF0
		// (set) Token: 0x06002E26 RID: 11814 RVA: 0x00125B04 File Offset: 0x00124F04
		public bool? IsKey { get; protected set; }

		// Token: 0x1700076C RID: 1900
		// (get) Token: 0x06002E27 RID: 11815 RVA: 0x00125B18 File Offset: 0x00124F18
		// (set) Token: 0x06002E28 RID: 11816 RVA: 0x00125B2C File Offset: 0x00124F2C
		public bool? IsLong { get; protected set; }

		// Token: 0x1700076D RID: 1901
		// (get) Token: 0x06002E29 RID: 11817 RVA: 0x00125B40 File Offset: 0x00124F40
		// (set) Token: 0x06002E2A RID: 11818 RVA: 0x00125B54 File Offset: 0x00124F54
		public bool? IsReadOnly { get; protected set; }

		// Token: 0x1700076E RID: 1902
		// (get) Token: 0x06002E2B RID: 11819 RVA: 0x00125B68 File Offset: 0x00124F68
		// (set) Token: 0x06002E2C RID: 11820 RVA: 0x00125B7C File Offset: 0x00124F7C
		public bool? IsUnique { get; protected set; }

		// Token: 0x1700076F RID: 1903
		// (get) Token: 0x06002E2D RID: 11821 RVA: 0x00125B90 File Offset: 0x00124F90
		// (set) Token: 0x06002E2E RID: 11822 RVA: 0x00125BA4 File Offset: 0x00124FA4
		public int? NumericPrecision { get; protected set; }

		// Token: 0x17000770 RID: 1904
		// (get) Token: 0x06002E2F RID: 11823 RVA: 0x00125BB8 File Offset: 0x00124FB8
		// (set) Token: 0x06002E30 RID: 11824 RVA: 0x00125BCC File Offset: 0x00124FCC
		public int? NumericScale { get; protected set; }

		// Token: 0x17000771 RID: 1905
		// (get) Token: 0x06002E31 RID: 11825 RVA: 0x00125BE0 File Offset: 0x00124FE0
		// (set) Token: 0x06002E32 RID: 11826 RVA: 0x00125BF4 File Offset: 0x00124FF4
		public string UdtAssemblyQualifiedName { get; protected set; }

		// Token: 0x17000772 RID: 1906
		// (get) Token: 0x06002E33 RID: 11827 RVA: 0x00125C08 File Offset: 0x00125008
		// (set) Token: 0x06002E34 RID: 11828 RVA: 0x00125C1C File Offset: 0x0012501C
		public Type DataType { get; protected set; }

		// Token: 0x17000773 RID: 1907
		// (get) Token: 0x06002E35 RID: 11829 RVA: 0x00125C30 File Offset: 0x00125030
		// (set) Token: 0x06002E36 RID: 11830 RVA: 0x00125C44 File Offset: 0x00125044
		public string DataTypeName { get; protected set; }

		// Token: 0x17000774 RID: 1908
		public virtual object this[string property]
		{
			get
			{
				uint num = <PrivateImplementationDetails><System_Data_netmodule>.ComputeStringHash(property);
				if (num <= 2477638934U)
				{
					if (num <= 1067318116U)
					{
						if (num <= 687909556U)
						{
							if (num != 405521230U)
							{
								if (num == 687909556U)
								{
									if (property == "ColumnOrdinal")
									{
										return this.ColumnOrdinal;
									}
								}
							}
							else if (property == "DataTypeName")
							{
								return this.DataTypeName;
							}
						}
						else if (num != 720006947U)
						{
							if (num != 1005639113U)
							{
								if (num == 1067318116U)
								{
									if (property == "ColumnName")
									{
										return this.ColumnName;
									}
								}
							}
							else if (property == "IsHidden")
							{
								return this.IsHidden;
							}
						}
						else if (property == "IsLong")
						{
							return this.IsLong;
						}
					}
					else if (num <= 2215472237U)
					{
						if (num != 1154057342U)
						{
							if (num != 1309233724U)
							{
								if (num == 2215472237U)
								{
									if (property == "DataType")
									{
										return this.DataType;
									}
								}
							}
							else if (property == "IsKey")
							{
								return this.IsKey;
							}
						}
						else if (property == "ColumnSize")
						{
							return this.ColumnSize;
						}
					}
					else if (num != 2239129947U)
					{
						if (num != 2380251540U)
						{
							if (num == 2477638934U)
							{
								if (property == "IsUnique")
								{
									return this.IsUnique;
								}
							}
						}
						else if (property == "NumericPrecision")
						{
							return this.NumericPrecision;
						}
					}
					else if (property == "IsExpression")
					{
						return this.IsExpression;
					}
				}
				else if (num <= 3042527364U)
				{
					if (num <= 2711511624U)
					{
						if (num != 2504653387U)
						{
							if (num != 2586490225U)
							{
								if (num == 2711511624U)
								{
									if (property == "BaseServerName")
									{
										return this.BaseServerName;
									}
								}
							}
							else if (property == "UdtAssemblyQualifiedName")
							{
								return this.UdtAssemblyQualifiedName;
							}
						}
						else if (property == "IsIdentity")
						{
							return this.IsIdentity;
						}
					}
					else if (num != 2741140585U)
					{
						if (num != 2757192823U)
						{
							if (num == 3042527364U)
							{
								if (property == "BaseCatalogName")
								{
									return this.BaseCatalogName;
								}
							}
						}
						else if (property == "BaseTableName")
						{
							return this.BaseTableName;
						}
					}
					else if (property == "BaseColumnName")
					{
						return this.BaseColumnName;
					}
				}
				else if (num <= 3656290791U)
				{
					if (num != 3115085976U)
					{
						if (num != 3173893005U)
						{
							if (num == 3656290791U)
							{
								if (property == "IsReadOnly")
								{
									return this.IsReadOnly;
								}
							}
						}
						else if (property == "AllowDBNull")
						{
							return this.AllowDBNull;
						}
					}
					else if (property == "BaseSchemaName")
					{
						return this.BaseSchemaName;
					}
				}
				else if (num != 3912158903U)
				{
					if (num != 3938522122U)
					{
						if (num == 4233439846U)
						{
							if (property == "IsAliased")
							{
								return this.IsAliased;
							}
						}
					}
					else if (property == "NumericScale")
					{
						return this.NumericScale;
					}
				}
				else if (property == "IsAutoIncrement")
				{
					return this.IsAutoIncrement;
				}
				return null;
			}
		}
	}
}
