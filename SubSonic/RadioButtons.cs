using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace SubSonic
{
	/// <summary>
	/// Summary for the RadioButtons class
	/// </summary>
	// Token: 0x02000006 RID: 6
	[ToolboxData("<{0}:RadioButtons runat=server></{0}:RadioButtons>")]
	public class RadioButtons : RadioButtonList
	{
		/// <summary>
		/// Gets or sets the prompt text.
		/// </summary>
		/// <value>The prompt text.</value>
		// Token: 0x17000030 RID: 48
		// (get) Token: 0x060000D4 RID: 212 RVA: 0x00005B9B File Offset: 0x00003D9B
		// (set) Token: 0x060000D5 RID: 213 RVA: 0x00005BA3 File Offset: 0x00003DA3
		public string PromptText
		{
			get
			{
				return this.promptText;
			}
			set
			{
				this.promptText = value;
			}
		}

		/// <summary>
		/// Gets or sets the prompt value.
		/// </summary>
		/// <value>The prompt value.</value>
		// Token: 0x17000031 RID: 49
		// (get) Token: 0x060000D6 RID: 214 RVA: 0x00005BAC File Offset: 0x00003DAC
		// (set) Token: 0x060000D7 RID: 215 RVA: 0x00005BB4 File Offset: 0x00003DB4
		public string PromptValue
		{
			get
			{
				return this.promptValue;
			}
			set
			{
				this.promptValue = value;
			}
		}

		/// <summary>
		/// Gets or sets a value indicating whether [show prompt].
		/// </summary>
		/// <value><c>true</c> if [show prompt]; otherwise, <c>false</c>.</value>
		// Token: 0x17000032 RID: 50
		// (get) Token: 0x060000D8 RID: 216 RVA: 0x00005BBD File Offset: 0x00003DBD
		// (set) Token: 0x060000D9 RID: 217 RVA: 0x00005BC5 File Offset: 0x00003DC5
		public bool ShowPrompt
		{
			get
			{
				return this.showPrompt;
			}
			set
			{
				this.showPrompt = value;
			}
		}

		/// <summary>
		/// Gets or sets the name of the provider.
		/// </summary>
		/// <value>The name of the provider.</value>
		// Token: 0x17000033 RID: 51
		// (get) Token: 0x060000DA RID: 218 RVA: 0x00005BCE File Offset: 0x00003DCE
		// (set) Token: 0x060000DB RID: 219 RVA: 0x00005BD6 File Offset: 0x00003DD6
		public string ProviderName
		{
			get
			{
				return this.providerName;
			}
			set
			{
				this.providerName = value;
			}
		}

		/// <summary>
		/// Gets or sets the name of the table.
		/// </summary>
		/// <value>The name of the table.</value>
		// Token: 0x17000034 RID: 52
		// (get) Token: 0x060000DC RID: 220 RVA: 0x00005BDF File Offset: 0x00003DDF
		// (set) Token: 0x060000DD RID: 221 RVA: 0x00005BE7 File Offset: 0x00003DE7
		public string TableName
		{
			get
			{
				return this.tableName;
			}
			set
			{
				this.tableName = value;
			}
		}

		/// <summary>
		/// Gets or sets the text field.
		/// </summary>
		/// <value>The text field.</value>
		// Token: 0x17000035 RID: 53
		// (get) Token: 0x060000DE RID: 222 RVA: 0x00005BF0 File Offset: 0x00003DF0
		// (set) Token: 0x060000DF RID: 223 RVA: 0x00005BF8 File Offset: 0x00003DF8
		public string TextField
		{
			get
			{
				return this.textField;
			}
			set
			{
				this.textField = value;
			}
		}

		/// <summary>
		/// Gets or sets the value field.
		/// </summary>
		/// <value>The value field.</value>
		// Token: 0x17000036 RID: 54
		// (get) Token: 0x060000E0 RID: 224 RVA: 0x00005C01 File Offset: 0x00003E01
		// (set) Token: 0x060000E1 RID: 225 RVA: 0x00005C09 File Offset: 0x00003E09
		public string ValueField
		{
			get
			{
				return this.valueField;
			}
			set
			{
				this.valueField = value;
			}
		}

		/// <summary>
		/// Gets or sets the order field.
		/// </summary>
		/// <value>The order field.</value>
		// Token: 0x17000037 RID: 55
		// (get) Token: 0x060000E2 RID: 226 RVA: 0x00005C12 File Offset: 0x00003E12
		// (set) Token: 0x060000E3 RID: 227 RVA: 0x00005C1A File Offset: 0x00003E1A
		public string OrderField
		{
			get
			{
				return this.orderField;
			}
			set
			{
				this.orderField = value;
			}
		}

		/// <summary>
		/// Handles the <see cref="E:System.Web.UI.Control.Init" /> event.
		/// </summary>
		/// <param name="e">An <see cref="T:System.EventArgs" /> object that contains the event data.</param>
		// Token: 0x060000E4 RID: 228 RVA: 0x00005C24 File Offset: 0x00003E24
		protected override void OnInit(EventArgs e)
		{
			base.OnInit(e);
			if (!base.DesignMode && this.Items.Count == 0 && !string.IsNullOrEmpty(this.tableName))
			{
				DataProvider instance = DataService.GetInstance(this.ProviderName);
				SqlQuery sqlQuery = new Select(instance).From(this.tableName);
				sqlQuery.CheckLogicalDelete();
				if (string.IsNullOrEmpty(this.valueField) || string.IsNullOrEmpty(this.textField))
				{
					TableSchema.Table schema = DataService.GetSchema(this.tableName, this.providerName, TableType.Table);
					if (schema == null)
					{
						throw new Exception(string.Concat(new string[]
						{
							"Table name '",
							this.tableName,
							"' using Provider '",
							this.providerName,
							"' doesn't work"
						}));
					}
					if (string.IsNullOrEmpty(this.valueField))
					{
						this.valueField = schema.PrimaryKey.ColumnName;
					}
					if (string.IsNullOrEmpty(this.textField))
					{
						this.textField = ((schema.Columns.Count > 1) ? schema.Columns[1].ColumnName : schema.Columns[0].ColumnName);
					}
				}
				sqlQuery.SelectColumnList = new string[]
				{
					this.valueField,
					this.textField
				};
				if (!string.IsNullOrEmpty(this.OrderField))
				{
					sqlQuery.OrderAsc(new string[]
					{
						this.OrderField
					});
				}
				else
				{
					sqlQuery.OrderAsc(new string[]
					{
						this.textField
					});
				}
				IDataReader dataReader = null;
				try
				{
					dataReader = sqlQuery.ExecuteReader();
					while (dataReader.Read())
					{
						ListItem item = new ListItem(dataReader[1].ToString(), dataReader[0].ToString());
						this.Items.Add(item);
					}
				}
				catch (DataException ex)
				{
					throw new Exception("Error loading up ListItems for " + this.ClientID + ": " + ex.Message);
				}
				finally
				{
					if (dataReader != null)
					{
						dataReader.Close();
					}
				}
				ListItem item2 = new ListItem(this.promptText, this.PromptValue);
				if (this.showPrompt)
				{
					this.Items.Insert(0, item2);
				}
			}
		}

		// Token: 0x04000041 RID: 65
		private string orderField = string.Empty;

		// Token: 0x04000042 RID: 66
		private string promptText = "None";

		// Token: 0x04000043 RID: 67
		private string promptValue = string.Empty;

		// Token: 0x04000044 RID: 68
		private string providerName = string.Empty;

		// Token: 0x04000045 RID: 69
		private bool showPrompt;

		// Token: 0x04000046 RID: 70
		private string tableName = string.Empty;

		// Token: 0x04000047 RID: 71
		private string textField = string.Empty;

		// Token: 0x04000048 RID: 72
		private string valueField = string.Empty;
	}
}
