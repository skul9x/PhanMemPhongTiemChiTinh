using System;
using System.Data;
using System.Data.SqlClient;
using CommonLibrary;
using DataAccessLayer.DAL;

namespace Objects
{
	// Token: 0x02000003 RID: 3
	public class CountryController
	{
		// Token: 0x06000002 RID: 2 RVA: 0x00002058 File Offset: 0x00000258
		public CountryController()
		{
		}

		// Token: 0x06000003 RID: 3 RVA: 0x00002063 File Offset: 0x00000263
		public CountryController(CountryInfor Infor)
		{
			this.Infor = Infor;
		}

		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000004 RID: 4 RVA: 0x00002078 File Offset: 0x00000278
		// (set) Token: 0x06000005 RID: 5 RVA: 0x00002090 File Offset: 0x00000290
		public CountryInfor _Infor
		{
			get
			{
				return this.Infor;
			}
			set
			{
				this.Infor = value;
			}
		}

		// Token: 0x06000006 RID: 6 RVA: 0x0000209C File Offset: 0x0000029C
		public ResultType Insert(SqlTransaction Trans)
		{
			ResultType result;
			try
			{
				if (this.Exists(Trans))
				{
					result = 3;
				}
				else
				{
					string commandText = string.Concat(new object[]
					{
						"INSERT INTO L_CountryList(Country_ID,Country_Name,[Desc],Pos) VALUES(N'",
						this.Infor.Country_ID,
						"',N'",
						this.Infor.Country_Name,
						"',N'",
						this.Infor.Desc,
						"',",
						this.Infor.Pos,
						")"
					});
					if (DataAccess.ExecuteNonQuery(Trans, CommandType.Text, commandText) > 0)
					{
						result = 0;
					}
					else
					{
						result = -1;
					}
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg(ex.Message);
				result = -1;
			}
			return result;
		}

		// Token: 0x06000007 RID: 7 RVA: 0x00002188 File Offset: 0x00000388
		public ResultType Update(SqlTransaction Trans)
		{
			ResultType result;
			try
			{
				string commandText;
				if (this.Infor.Pos != this.Infor.OldPos)
				{
					commandText = string.Concat(new object[]
					{
						"UPDATE  L_CountryList SET pos=",
						this.Infor.OldPos,
						" WHERE pos=",
						this.Infor.Pos
					});
					DataAccess.ExecuteNonQuery(Trans, CommandType.Text, commandText);
				}
				commandText = string.Concat(new object[]
				{
					"UPDATE L_CountryList SET Country_Name=N'",
					this.Infor.Country_Name,
					"',[Desc]=N'",
					this.Infor.Desc,
					"',Pos=",
					this.Infor.Pos,
					" WHERE Country_ID=N'",
					this.Infor.Country_ID,
					"'"
				});
				if (DataAccess.ExecuteNonQuery(Trans, CommandType.Text, commandText) > 0)
				{
					result = 1;
				}
				else
				{
					result = -1;
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg(ex.Message);
				result = -1;
			}
			return result;
		}

		// Token: 0x06000008 RID: 8 RVA: 0x000022D8 File Offset: 0x000004D8
		public ResultType Delete(SqlTransaction Trans)
		{
			ResultType result;
			try
			{
				string commandText = "DELETE FROM L_CountryList WHERE Country_ID=N'" + this.Infor.Country_ID + "'";
				if (!this.CanDelete())
				{
					result = 4;
				}
				else if (DataAccess.ExecuteNonQuery(Trans, CommandType.Text, commandText) > 0)
				{
					result = 2;
				}
				else
				{
					result = -1;
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg(ex.Message);
				result = -1;
			}
			return result;
		}

		// Token: 0x06000009 RID: 9 RVA: 0x00002354 File Offset: 0x00000554
		public static CountryInfor GetInfor(DataRow dr)
		{
			CountryInfor countryInfor = new CountryInfor();
			CountryInfor result;
			if (dr != null)
			{
				countryInfor.Country_ID = Utility.sDbnull(dr["Country_ID"]);
				countryInfor.Country_Name = Utility.sDbnull(dr["Country_Name"]);
				countryInfor.Pos = Utility.Int16Dbnull(dr["Pos"]);
				countryInfor.Desc = Utility.sDbnull(dr["Desc"]);
				result = countryInfor;
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x0600000A RID: 10 RVA: 0x000023D4 File Offset: 0x000005D4
		public static CountryInfor GetInfor(string ID)
		{
			DataSet data = new CountryController().GetData("Country_ID='" + ID + "'");
			CountryInfor countryInfor = new CountryInfor();
			CountryInfor result;
			if (data != null)
			{
				if (data.Tables.Count > 0 && data.Tables[0].Rows.Count > 0)
				{
					countryInfor.Country_ID = Utility.sDbnull(data.Tables[0].Rows[0]["Country_ID"]);
					countryInfor.Country_Name = Utility.sDbnull(data.Tables[0].Rows[0]["Country_Name"]);
					countryInfor.Pos = Utility.Int16Dbnull(data.Tables[0].Rows[0]["Pos"]);
					countryInfor.Desc = Utility.sDbnull(data.Tables[0].Rows[0]["Desc"]);
					result = countryInfor;
				}
				else
				{
					result = null;
				}
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x0600000B RID: 11 RVA: 0x00002504 File Offset: 0x00000704
		public static void CreateDatarowFromObjectInfor(ref DataRow dr, CountryInfor Infor)
		{
			if (Infor != null)
			{
				dr["Country_ID"] = Utility.sDbnull(Infor.Country_ID);
				dr["Country_Name"] = Utility.sDbnull(Infor.Country_Name);
				dr["Pos"] = Utility.Int16Dbnull(Infor.Pos);
				dr["Desc"] = Utility.sDbnull(Infor.Desc);
			}
		}

		// Token: 0x0600000C RID: 12 RVA: 0x00002588 File Offset: 0x00000788
		public DataSet GetData(string Condition)
		{
			DataSet result;
			try
			{
				result = DataAccess.ExecuteDataset(globalModule.SqlConn, CommandType.Text, "SELECT *, 0 as OldPosFROM L_CountryList WHERE " + Condition);
			}
			catch (Exception ex)
			{
				result = null;
			}
			return result;
		}

		// Token: 0x0600000D RID: 13 RVA: 0x000025C8 File Offset: 0x000007C8
		public DataSet GetAllData()
		{
			DataSet result;
			try
			{
				result = DataAccess.ExecuteDataset(globalModule.SqlConn, CommandType.Text, "SELECT *,0 as OldPos FROM L_CountryList ORDER BY Pos,Country_Name");
			}
			catch (Exception ex)
			{
				result = null;
			}
			return result;
		}

		// Token: 0x0600000E RID: 14 RVA: 0x00002604 File Offset: 0x00000804
		private bool CanDelete()
		{
			return true;
		}

		// Token: 0x0600000F RID: 15 RVA: 0x00002618 File Offset: 0x00000818
		private bool Exists(SqlTransaction Trans)
		{
			bool result;
			try
			{
				DataSet dataSet = DataAccess.ExecuteDataset(Trans, CommandType.Text, "SELECT * FROM L_CountryList WHERE Country_ID=N'" + this.Infor.Country_ID + "'");
				if (dataSet.Tables.Count > 0 && dataSet.Tables[0].Rows.Count > 0)
				{
					result = true;
				}
				else
				{
					result = false;
				}
			}
			catch (Exception ex)
			{
				result = false;
			}
			return result;
		}

		// Token: 0x06000010 RID: 16 RVA: 0x000026A0 File Offset: 0x000008A0
		private bool Exists()
		{
			bool result;
			try
			{
				DataSet dataSet = DataAccess.ExecuteDataset(globalModule.SqlConn, CommandType.Text, "SELECT * FROM L_CountryList WHERE Country_ID=N'" + this.Infor.Country_ID + "'");
				if (dataSet.Tables.Count > 0 && dataSet.Tables[0].Rows.Count > 0)
				{
					result = true;
				}
				else
				{
					result = false;
				}
			}
			catch (Exception ex)
			{
				result = false;
			}
			return result;
		}

		// Token: 0x04000006 RID: 6
		public CountryInfor Infor;
	}
}
