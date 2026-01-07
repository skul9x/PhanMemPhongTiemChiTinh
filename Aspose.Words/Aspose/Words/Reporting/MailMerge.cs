using System;
using System.Collections.Specialized;
using System.Data;
using System.Data.OleDb;
using System.Runtime.CompilerServices;
using Aspose.Words.Fields;
using Aspose.Words.NS055;
using Aspose.Words.NS066;

namespace Aspose.Words.Reporting
{
	// Token: 0x0200064C RID: 1612
	public class MailMerge
	{
		// Token: 0x06003DDB RID: 15835 RVA: 0x00144138 File Offset: 0x00142338
		internal MailMerge(Document doc)
		{
			this.f0004d9 = doc;
		}

		// Token: 0x06003DDC RID: 15836 RVA: 0x00144148 File Offset: 0x00142348
		public void Execute(IMailMergeDataSource dataSource)
		{
			if (dataSource == null)
			{
				throw new ArgumentNullException("dataSource");
			}
			c00056c c00056c = new c00056c(this.f0004d9);
			if (c00056c.m000909(this, dataSource) == 0)
			{
				this.f0004d9.EnsureMinimum();
			}
		}

		// Token: 0x06003DDD RID: 15837 RVA: 0x00144184 File Offset: 0x00142384
		public void Execute(string[] fieldNames, object[] values)
		{
			this.Execute(new c00056e(fieldNames, values));
		}

		// Token: 0x06003DDE RID: 15838 RVA: 0x00144194 File Offset: 0x00142394
		public void Execute(DataTable table)
		{
			if (table == null)
			{
				throw new ArgumentNullException("table");
			}
			this.Execute(new c000570(table));
		}

		// Token: 0x06003DDF RID: 15839 RVA: 0x001441B0 File Offset: 0x001423B0
		public void ExecuteADO(object recordset)
		{
			if (recordset == null)
			{
				throw new ArgumentNullException("recordset");
			}
			this.Execute(MailMerge.m000c52(recordset));
		}

		// Token: 0x06003DE0 RID: 15840 RVA: 0x001441CC File Offset: 0x001423CC
		public void Execute(IDataReader dataReader)
		{
			if (dataReader == null)
			{
				throw new ArgumentNullException("dataReader");
			}
			this.Execute(new c000571(dataReader, ""));
		}

		// Token: 0x06003DE1 RID: 15841 RVA: 0x001441F0 File Offset: 0x001423F0
		public void Execute(DataView dataView)
		{
			if (dataView == null)
			{
				throw new ArgumentNullException("dataView");
			}
			this.Execute(new c000572(dataView));
		}

		// Token: 0x06003DE2 RID: 15842 RVA: 0x0014420C File Offset: 0x0014240C
		public void Execute(DataRow row)
		{
			if (row == null)
			{
				throw new ArgumentNullException("row");
			}
			this.Execute(new c000573(row));
		}

		// Token: 0x06003DE3 RID: 15843 RVA: 0x00144228 File Offset: 0x00142428
		public void ExecuteWithRegions(IMailMergeDataSource dataSource)
		{
			if (dataSource == null)
			{
				throw new ArgumentNullException("dataSource");
			}
			c000574 c = c000575.m0013b8(this.f0004d9);
			foreach (object obj in c)
			{
				c00056c c00056c = (c00056c)obj;
				if (string.Compare(c00056c.p0000a1, dataSource.TableName, true) == 0)
				{
					c00056c.m000909(this, dataSource);
					break;
				}
			}
		}

		// Token: 0x06003DE4 RID: 15844 RVA: 0x001442B0 File Offset: 0x001424B0
		public void ExecuteWithRegions(DataSet dataSet)
		{
			if (dataSet == null)
			{
				throw new ArgumentNullException("dataSet");
			}
			c000574 c = c000575.m0013b8(this.f0004d9);
			for (int i = 0; i < c.Count; i++)
			{
				c00056c c00056c = c.get_p000013(i);
				DataTable dataTable = dataSet.Tables[c00056c.p0000a1];
				if (dataTable == null)
				{
					throw new InvalidOperationException(string.Format(string.Intern("Cannot find table '{0}' in the dataset."), c00056c.p0000a1));
				}
				IMailMergeDataSource p = new c000570(dataTable);
				c00056c.m000909(this, p);
			}
		}

		// Token: 0x06003DE5 RID: 15845 RVA: 0x00144334 File Offset: 0x00142534
		public void ExecuteWithRegions(DataTable dataTable)
		{
			if (dataTable == null)
			{
				throw new ArgumentNullException("dataTable");
			}
			this.ExecuteWithRegions(new c000570(dataTable));
		}

		// Token: 0x06003DE6 RID: 15846 RVA: 0x00144350 File Offset: 0x00142550
		public void ExecuteWithRegionsADO(object recordset, string tableName)
		{
			if (recordset == null)
			{
				throw new ArgumentNullException("recordset");
			}
			DataTable dataTable = MailMerge.m000c52(recordset);
			dataTable.TableName = tableName;
			this.ExecuteWithRegions(dataTable);
		}

		// Token: 0x06003DE7 RID: 15847 RVA: 0x00144380 File Offset: 0x00142580
		public void ExecuteWithRegions(DataView dataView)
		{
			if (dataView == null)
			{
				throw new ArgumentNullException("dataView");
			}
			this.ExecuteWithRegions(new c000572(dataView));
		}

		// Token: 0x06003DE8 RID: 15848 RVA: 0x0014439C File Offset: 0x0014259C
		public void ExecuteWithRegions(IDataReader dataReader, string tableName)
		{
			if (dataReader == null)
			{
				throw new ArgumentNullException("dataReader");
			}
			this.ExecuteWithRegions(new c000571(dataReader, tableName));
		}

		// Token: 0x06003DE9 RID: 15849 RVA: 0x001443BC File Offset: 0x001425BC
		public string[] GetFieldNames()
		{
			c0004db c0004db = c0004dc.m000ca9(this.f0004d9);
			StringCollection stringCollection = new StringCollection();
			for (int i = 0; i < c0004db.Count; i++)
			{
				c0004cc c0004cc = c0004db.get_p000013(i) as c0004cc;
				if (c0004cc != null)
				{
					if (c0004cc.p0001e2.Length > 0)
					{
						stringCollection.Add(string.Format("{0}:{1}", c0004cc.p0001e2, c0004cc.p00035e));
					}
					else
					{
						stringCollection.Add(c0004cc.p00035e);
					}
				}
			}
			string[] array = new string[stringCollection.Count];
			stringCollection.CopyTo(array, 0);
			return array;
		}

		// Token: 0x06003DEA RID: 15850 RVA: 0x00144450 File Offset: 0x00142650
		public void DeleteFields()
		{
			c0004db c0004db = c0004dc.m000ca9(this.f0004d9);
			foreach (object obj in c0004db)
			{
				Field field = (Field)obj;
				if (field.Type == FieldType.FieldMergeField || field.Type == FieldType.FieldNext)
				{
					field.Remove();
				}
			}
		}

		// Token: 0x17000E83 RID: 3715
		// (get) Token: 0x06003DEB RID: 15851 RVA: 0x001444C4 File Offset: 0x001426C4
		// (set) Token: 0x06003DEC RID: 15852 RVA: 0x001444CC File Offset: 0x001426CC
		public bool RemoveEmptyParagraphs
		{
			get
			{
				return this.f001620;
			}
			set
			{
				this.f001620 = value;
			}
		}

		// Token: 0x17000E84 RID: 3716
		// (get) Token: 0x06003DED RID: 15853 RVA: 0x001444D8 File Offset: 0x001426D8
		// (set) Token: 0x06003DEE RID: 15854 RVA: 0x001444E0 File Offset: 0x001426E0
		public bool UseNonMergeFields
		{
			get
			{
				return this.f001621;
			}
			set
			{
				this.f001621 = value;
			}
		}

		// Token: 0x17000E85 RID: 3717
		// (get) Token: 0x06003DEF RID: 15855 RVA: 0x001444EC File Offset: 0x001426EC
		public MappedDataFieldCollection MappedDataFields
		{
			get
			{
				if (this.f001622 == null)
				{
					this.f001622 = new MappedDataFieldCollection();
				}
				return this.f001622;
			}
		}

		// Token: 0x14000008 RID: 8
		// (add) Token: 0x06003DF0 RID: 15856 RVA: 0x00144508 File Offset: 0x00142708
		// (remove) Token: 0x06003DF1 RID: 15857 RVA: 0x00144524 File Offset: 0x00142724
		public event MergeFieldEventHandler MergeField
		{
			[MethodImpl(MethodImplOptions.Synchronized)]
			add
			{
				this.f00161e = (MergeFieldEventHandler)Delegate.Combine(this.f00161e, value);
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			remove
			{
				this.f00161e = (MergeFieldEventHandler)Delegate.Remove(this.f00161e, value);
			}
		}

		// Token: 0x14000009 RID: 9
		// (add) Token: 0x06003DF2 RID: 15858 RVA: 0x00144540 File Offset: 0x00142740
		// (remove) Token: 0x06003DF3 RID: 15859 RVA: 0x0014455C File Offset: 0x0014275C
		public event MergeImageFieldEventHandler MergeImageField
		{
			[MethodImpl(MethodImplOptions.Synchronized)]
			add
			{
				this.f00161f = (MergeImageFieldEventHandler)Delegate.Combine(this.f00161f, value);
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			remove
			{
				this.f00161f = (MergeImageFieldEventHandler)Delegate.Remove(this.f00161f, value);
			}
		}

		// Token: 0x06003DF4 RID: 15860 RVA: 0x00144578 File Offset: 0x00142778
		internal string m000c4f(string p0)
		{
			if (this.f001622 != null)
			{
				string text = this.f001622[p0];
				if (text != null)
				{
					return text;
				}
			}
			return p0;
		}

		// Token: 0x06003DF5 RID: 15861 RVA: 0x001445A0 File Offset: 0x001427A0
		internal void m000c50(MergeFieldEventArgs p0)
		{
			if (this.f00161e != null)
			{
				this.f00161e(this, p0);
			}
		}

		// Token: 0x06003DF6 RID: 15862 RVA: 0x001445B8 File Offset: 0x001427B8
		internal void m000c51(MergeImageFieldEventArgs p0)
		{
			if (this.f00161f != null)
			{
				this.f00161f(this, p0);
			}
		}

		// Token: 0x06003DF7 RID: 15863 RVA: 0x001445D0 File Offset: 0x001427D0
		internal Document m000873()
		{
			return this.f0004d9;
		}

		// Token: 0x06003DF8 RID: 15864 RVA: 0x001445D8 File Offset: 0x001427D8
		private static DataTable m000c52(object p0)
		{
			OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter();
			DataTable dataTable = new DataTable();
			oleDbDataAdapter.Fill(dataTable, p0);
			return dataTable;
		}

		// Token: 0x04002C76 RID: 11382
		private MergeFieldEventHandler f00161e;

		// Token: 0x04002C77 RID: 11383
		private MergeImageFieldEventHandler f00161f;

		// Token: 0x04002C78 RID: 11384
		private readonly Document f0004d9;

		// Token: 0x04002C79 RID: 11385
		private bool f001620;

		// Token: 0x04002C7A RID: 11386
		private bool f001621;

		// Token: 0x04002C7B RID: 11387
		private MappedDataFieldCollection f001622;
	}
}
