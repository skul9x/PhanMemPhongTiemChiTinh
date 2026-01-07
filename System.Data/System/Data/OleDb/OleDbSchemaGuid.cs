using System;
using System.Globalization;

namespace System.Data.OleDb
{
	/// <summary>Returns the type of schema table specified by the <see cref="M:System.Data.OleDb.OleDbConnection.GetOleDbSchemaTable(System.Guid,System.Object[])" /> method.</summary>
	/// <filterpriority>2</filterpriority>
	// Token: 0x02000264 RID: 612
	public sealed class OleDbSchemaGuid
	{
		// Token: 0x06002661 RID: 9825 RVA: 0x00103BAC File Offset: 0x00102FAC
		internal static string GetTextFromValue(Guid guid)
		{
			if (guid == OleDbSchemaGuid.Primary_Keys)
			{
				return "Primary_Keys";
			}
			if (guid == OleDbSchemaGuid.Indexes)
			{
				return "Indexes";
			}
			if (guid == OleDbSchemaGuid.Procedure_Parameters)
			{
				return "Procedure_Parameters";
			}
			if (guid == OleDbSchemaGuid.Procedures)
			{
				return "Procedures";
			}
			if (guid == OleDbSchemaGuid.Tables_Info)
			{
				return "Tables_Info";
			}
			if (guid == OleDbSchemaGuid.Trustee)
			{
				return "Trustee";
			}
			if (guid == OleDbSchemaGuid.Assertions)
			{
				return "Assertions";
			}
			if (guid == OleDbSchemaGuid.Catalogs)
			{
				return "Catalogs";
			}
			if (guid == OleDbSchemaGuid.Character_Sets)
			{
				return "Character_Sets";
			}
			if (guid == OleDbSchemaGuid.Collations)
			{
				return "Collations";
			}
			if (guid == OleDbSchemaGuid.Columns)
			{
				return "Columns";
			}
			if (guid == OleDbSchemaGuid.Check_Constraints)
			{
				return "Check_Constraints";
			}
			if (guid == OleDbSchemaGuid.Constraint_Column_Usage)
			{
				return "Constraint_Column_Usage";
			}
			if (guid == OleDbSchemaGuid.Constraint_Table_Usage)
			{
				return "Constraint_Table_Usage";
			}
			if (guid == OleDbSchemaGuid.Key_Column_Usage)
			{
				return "Key_Column_Usage";
			}
			if (guid == OleDbSchemaGuid.Referential_Constraints)
			{
				return "Referential_Constraints";
			}
			if (guid == OleDbSchemaGuid.Table_Constraints)
			{
				return "Table_Constraints";
			}
			if (guid == OleDbSchemaGuid.Column_Domain_Usage)
			{
				return "Column_Domain_Usage";
			}
			if (guid == OleDbSchemaGuid.Column_Privileges)
			{
				return "Column_Privileges";
			}
			if (guid == OleDbSchemaGuid.Table_Privileges)
			{
				return "Table_Privileges";
			}
			if (guid == OleDbSchemaGuid.Usage_Privileges)
			{
				return "Usage_Privileges";
			}
			if (guid == OleDbSchemaGuid.Schemata)
			{
				return "Schemata";
			}
			if (guid == OleDbSchemaGuid.Sql_Languages)
			{
				return "Sql_Languages";
			}
			if (guid == OleDbSchemaGuid.Statistics)
			{
				return "Statistics";
			}
			if (guid == OleDbSchemaGuid.Tables)
			{
				return "Tables";
			}
			if (guid == OleDbSchemaGuid.Translations)
			{
				return "Translations";
			}
			if (guid == OleDbSchemaGuid.Provider_Types)
			{
				return "Provider_Types";
			}
			if (guid == OleDbSchemaGuid.Views)
			{
				return "Views";
			}
			if (guid == OleDbSchemaGuid.View_Column_Usage)
			{
				return "View_Column_Usage";
			}
			if (guid == OleDbSchemaGuid.View_Table_Usage)
			{
				return "View_Table_Usage";
			}
			if (guid == OleDbSchemaGuid.Foreign_Keys)
			{
				return "Foreign_Keys";
			}
			if (guid == OleDbSchemaGuid.Procedure_Columns)
			{
				return "Procedure_Columns";
			}
			if (guid == OleDbSchemaGuid.Table_Statistics)
			{
				return "Table_Statistics";
			}
			if (guid == OleDbSchemaGuid.Check_Constraints_By_Table)
			{
				return "Check_Constraints_By_Table";
			}
			return "{" + guid.ToString("D", CultureInfo.InvariantCulture) + ")";
		}

		/// <summary>Returns the tables (including views) that are accessible to a given user.</summary>
		/// <filterpriority>2</filterpriority>
		// Token: 0x0400178C RID: 6028
		public static readonly Guid Tables_Info = new Guid(3367314144U, 23795, 4558, 173, 229, 0, 170, 0, 68, 119, 61);

		/// <summary>Identifies the trustees defined in the data source.</summary>
		/// <filterpriority>2</filterpriority>
		// Token: 0x0400178D RID: 6029
		public static readonly Guid Trustee = new Guid(3367314159U, 23795, 4558, 173, 229, 0, 170, 0, 68, 119, 61);

		/// <summary>Returns the assertions defined in the catalog that is owned by a given user.</summary>
		/// <filterpriority>2</filterpriority>
		// Token: 0x0400178E RID: 6030
		public static readonly Guid Assertions = new Guid(3367313936U, 23795, 4558, 173, 229, 0, 170, 0, 68, 119, 61);

		/// <summary>Returns the physical attributes associated with catalogs accessible from the data source. Returns the assertions defined in the catalog that is owned by a given user.</summary>
		/// <filterpriority>2</filterpriority>
		// Token: 0x0400178F RID: 6031
		public static readonly Guid Catalogs = new Guid(3367313937U, 23795, 4558, 173, 229, 0, 170, 0, 68, 119, 61);

		/// <summary>Returns the character sets defined in the catalog that is accessible to a given user.</summary>
		/// <filterpriority>2</filterpriority>
		// Token: 0x04001790 RID: 6032
		public static readonly Guid Character_Sets = new Guid(3367313938U, 23795, 4558, 173, 229, 0, 170, 0, 68, 119, 61);

		/// <summary>Returns the character collations defined in the catalog that is accessible to a given user.</summary>
		/// <filterpriority>2</filterpriority>
		// Token: 0x04001791 RID: 6033
		public static readonly Guid Collations = new Guid(3367313939U, 23795, 4558, 173, 229, 0, 170, 0, 68, 119, 61);

		/// <summary>Returns the columns of tables (including views) defined in the catalog that is accessible to a given user.</summary>
		/// <filterpriority>2</filterpriority>
		// Token: 0x04001792 RID: 6034
		public static readonly Guid Columns = new Guid(3367313940U, 23795, 4558, 173, 229, 0, 170, 0, 68, 119, 61);

		/// <summary>Returns the check constraints defined in the catalog that is owned by a given user.</summary>
		/// <filterpriority>2</filterpriority>
		// Token: 0x04001793 RID: 6035
		public static readonly Guid Check_Constraints = new Guid(3367313941U, 23795, 4558, 173, 229, 0, 170, 0, 68, 119, 61);

		/// <summary>Returns the columns used by referential constraints, unique constraints, check constraints, and assertions, defined in the catalog and owned by a given user.</summary>
		/// <filterpriority>2</filterpriority>
		// Token: 0x04001794 RID: 6036
		public static readonly Guid Constraint_Column_Usage = new Guid(3367313942U, 23795, 4558, 173, 229, 0, 170, 0, 68, 119, 61);

		/// <summary>Returns the tables that are used by referential constraints, unique constraints, check constraints, and assertions defined in the catalog and owned by a given user.</summary>
		/// <filterpriority>2</filterpriority>
		// Token: 0x04001795 RID: 6037
		public static readonly Guid Constraint_Table_Usage = new Guid(3367313943U, 23795, 4558, 173, 229, 0, 170, 0, 68, 119, 61);

		/// <summary>Returns the columns defined in the catalog that is constrained as keys by a given user.</summary>
		/// <filterpriority>2</filterpriority>
		// Token: 0x04001796 RID: 6038
		public static readonly Guid Key_Column_Usage = new Guid(3367313944U, 23795, 4558, 173, 229, 0, 170, 0, 68, 119, 61);

		/// <summary>Returns the referential constraints defined in the catalog that is owned by a given user.</summary>
		/// <filterpriority>2</filterpriority>
		// Token: 0x04001797 RID: 6039
		public static readonly Guid Referential_Constraints = new Guid(3367313945U, 23795, 4558, 173, 229, 0, 170, 0, 68, 119, 61);

		/// <summary>Returns the table constraints defined in the catalog that is owned by a given user.</summary>
		/// <filterpriority>2</filterpriority>
		// Token: 0x04001798 RID: 6040
		public static readonly Guid Table_Constraints = new Guid(3367313946U, 23795, 4558, 173, 229, 0, 170, 0, 68, 119, 61);

		/// <summary>Returns the columns defined in the catalog that are dependent on a domain defined in the catalog and owned by a given user.</summary>
		/// <filterpriority>2</filterpriority>
		// Token: 0x04001799 RID: 6041
		public static readonly Guid Column_Domain_Usage = new Guid(3367313947U, 23795, 4558, 173, 229, 0, 170, 0, 68, 119, 61);

		/// <summary>Returns the indexes defined in the catalog that is owned by a given user.</summary>
		/// <filterpriority>2</filterpriority>
		// Token: 0x0400179A RID: 6042
		public static readonly Guid Indexes = new Guid(3367313950U, 23795, 4558, 173, 229, 0, 170, 0, 68, 119, 61);

		/// <summary>Returns the privileges on columns of tables defined in the catalog that are available to or granted by a given user.</summary>
		/// <filterpriority>2</filterpriority>
		// Token: 0x0400179B RID: 6043
		public static readonly Guid Column_Privileges = new Guid(3367313953U, 23795, 4558, 173, 229, 0, 170, 0, 68, 119, 61);

		/// <summary>Returns the privileges on tables defined in the catalog that are available to, or granted by, a given user.</summary>
		/// <filterpriority>2</filterpriority>
		// Token: 0x0400179C RID: 6044
		public static readonly Guid Table_Privileges = new Guid(3367313954U, 23795, 4558, 173, 229, 0, 170, 0, 68, 119, 61);

		/// <summary>Returns the USAGE privileges on objects defined in the catalog that are available to or granted by a given user.</summary>
		/// <filterpriority>2</filterpriority>
		// Token: 0x0400179D RID: 6045
		public static readonly Guid Usage_Privileges = new Guid(3367313955U, 23795, 4558, 173, 229, 0, 170, 0, 68, 119, 61);

		/// <summary>Returns the procedures defined in the catalog that is owned by a given user.</summary>
		/// <filterpriority>2</filterpriority>
		// Token: 0x0400179E RID: 6046
		public static readonly Guid Procedures = new Guid(3367313956U, 23795, 4558, 173, 229, 0, 170, 0, 68, 119, 61);

		/// <summary>Returns the schema objects that are owned by a given user.</summary>
		/// <filterpriority>2</filterpriority>
		// Token: 0x0400179F RID: 6047
		public static readonly Guid Schemata = new Guid(3367313957U, 23795, 4558, 173, 229, 0, 170, 0, 68, 119, 61);

		/// <summary>Returns the conformance levels, options, and dialects supported by the SQL-implementation processing data defined in the catalog.</summary>
		/// <filterpriority>2</filterpriority>
		// Token: 0x040017A0 RID: 6048
		public static readonly Guid Sql_Languages = new Guid(3367313958U, 23795, 4558, 173, 229, 0, 170, 0, 68, 119, 61);

		/// <summary>Returns the statistics defined in the catalog that is owned by a given user.</summary>
		/// <filterpriority>2</filterpriority>
		// Token: 0x040017A1 RID: 6049
		public static readonly Guid Statistics = new Guid(3367313959U, 23795, 4558, 173, 229, 0, 170, 0, 68, 119, 61);

		/// <summary>Returns the tables (including views) defined in the catalog that are accessible to a given user.</summary>
		/// <filterpriority>2</filterpriority>
		// Token: 0x040017A2 RID: 6050
		public static readonly Guid Tables = new Guid(3367313961U, 23795, 4558, 173, 229, 0, 170, 0, 68, 119, 61);

		/// <summary>Returns the character translations defined in the catalog that is accessible to a given user.</summary>
		/// <filterpriority>2</filterpriority>
		// Token: 0x040017A3 RID: 6051
		public static readonly Guid Translations = new Guid(3367313962U, 23795, 4558, 173, 229, 0, 170, 0, 68, 119, 61);

		/// <summary>Returns the base data types supported by the .NET Framework Data Provider for OLE DB.</summary>
		/// <filterpriority>2</filterpriority>
		// Token: 0x040017A4 RID: 6052
		public static readonly Guid Provider_Types = new Guid(3367313964U, 23795, 4558, 173, 229, 0, 170, 0, 68, 119, 61);

		/// <summary>Returns the views defined in the catalog that is accessible to a given user.</summary>
		/// <filterpriority>2</filterpriority>
		// Token: 0x040017A5 RID: 6053
		public static readonly Guid Views = new Guid(3367313965U, 23795, 4558, 173, 229, 0, 170, 0, 68, 119, 61);

		/// <summary>Returns the columns on which viewed tables depend, as defined in the catalog and owned by a given user.</summary>
		/// <filterpriority>2</filterpriority>
		// Token: 0x040017A6 RID: 6054
		public static readonly Guid View_Column_Usage = new Guid(3367313966U, 23795, 4558, 173, 229, 0, 170, 0, 68, 119, 61);

		/// <summary>Returns the tables on which viewed tables, defined in the catalog and owned by a given user, are dependent.</summary>
		/// <filterpriority>2</filterpriority>
		// Token: 0x040017A7 RID: 6055
		public static readonly Guid View_Table_Usage = new Guid(3367313967U, 23795, 4558, 173, 229, 0, 170, 0, 68, 119, 61);

		/// <summary>Returns information about the parameters and return codes of procedures.</summary>
		/// <filterpriority>2</filterpriority>
		// Token: 0x040017A8 RID: 6056
		public static readonly Guid Procedure_Parameters = new Guid(3367314104U, 23795, 4558, 173, 229, 0, 170, 0, 68, 119, 61);

		/// <summary>Returns the foreign key columns defined in the catalog by a given user.</summary>
		/// <filterpriority>2</filterpriority>
		// Token: 0x040017A9 RID: 6057
		public static readonly Guid Foreign_Keys = new Guid(3367314116U, 23795, 4558, 173, 229, 0, 170, 0, 68, 119, 61);

		/// <summary>Returns the primary key columns defined in the catalog by a given user.</summary>
		/// <filterpriority>2</filterpriority>
		// Token: 0x040017AA RID: 6058
		public static readonly Guid Primary_Keys = new Guid(3367314117U, 23795, 4558, 173, 229, 0, 170, 0, 68, 119, 61);

		/// <summary>Returns information about the columns of rowsets returned by procedures.</summary>
		/// <filterpriority>2</filterpriority>
		// Token: 0x040017AB RID: 6059
		public static readonly Guid Procedure_Columns = new Guid(3367314121U, 23795, 4558, 173, 229, 0, 170, 0, 68, 119, 61);

		/// <summary>Describes the available set of statistics on tables in the provider.</summary>
		/// <filterpriority>2</filterpriority>
		// Token: 0x040017AC RID: 6060
		public static readonly Guid Table_Statistics = new Guid(3367314175U, 23795, 4558, 173, 229, 0, 170, 0, 68, 119, 61);

		/// <summary>Returns the check constraints defined in the catalog that is owned by a given user.</summary>
		/// <filterpriority>2</filterpriority>
		// Token: 0x040017AD RID: 6061
		public static readonly Guid Check_Constraints_By_Table = new Guid(3367314177U, 23795, 4558, 173, 229, 0, 170, 0, 68, 119, 61);

		/// <summary>Returns a list of schema rowsets, identified by their GUIDs, and a pointer to the descriptions of the restriction columns.</summary>
		/// <filterpriority>2</filterpriority>
		// Token: 0x040017AE RID: 6062
		public static readonly Guid SchemaGuids = new Guid(4079373467U, 6240, 19966, 183, 27, 41, 97, 178, 234, 145, 189);

		/// <summary>Returns a list of provider-specific keywords.</summary>
		/// <filterpriority>2</filterpriority>
		// Token: 0x040017AF RID: 6063
		public static readonly Guid DbInfoKeywords = new Guid(4079373468U, 6240, 19966, 183, 27, 41, 97, 178, 234, 145, 189);

		/// <summary>Returns a list of provider-specific literals used in text commands.</summary>
		/// <filterpriority>2</filterpriority>
		// Token: 0x040017B0 RID: 6064
		public static readonly Guid DbInfoLiterals = new Guid(4079373469U, 6240, 19966, 183, 27, 41, 97, 178, 234, 145, 189);
	}
}
