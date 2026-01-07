using System;
using System.ComponentModel;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using SubSonic.Utilities;

namespace SubSonic
{
	/// <summary>
	/// Summary for the DropDown class
	/// </summary>
	// Token: 0x0200009A RID: 154
	[ToolboxData("<{0}:DropDown runat=server></{0}:DropDown>")]
	[DefaultProperty("Text")]
	public class DropDown : DropDownList
	{
		/// <summary>
		/// Gets or sets the prompt text.
		/// </summary>
		/// <value>The prompt text.</value>
		// Token: 0x17000195 RID: 405
		// (get) Token: 0x06000894 RID: 2196 RVA: 0x00028FF4 File Offset: 0x000271F4
		// (set) Token: 0x06000895 RID: 2197 RVA: 0x00028FFC File Offset: 0x000271FC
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
		/// Gets or sets a value indicating whether [show prompt].
		/// </summary>
		/// <value><c>true</c> if [show prompt]; otherwise, <c>false</c>.</value>
		// Token: 0x17000196 RID: 406
		// (get) Token: 0x06000896 RID: 2198 RVA: 0x00029005 File Offset: 0x00027205
		// (set) Token: 0x06000897 RID: 2199 RVA: 0x0002900D File Offset: 0x0002720D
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
		/// Gets or sets the prompt value.
		/// </summary>
		/// <value>The prompt value.</value>
		// Token: 0x17000197 RID: 407
		// (get) Token: 0x06000898 RID: 2200 RVA: 0x00029016 File Offset: 0x00027216
		// (set) Token: 0x06000899 RID: 2201 RVA: 0x0002901E File Offset: 0x0002721E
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
		/// Gets or sets the name of the provider.
		/// </summary>
		/// <value>The name of the provider.</value>
		// Token: 0x17000198 RID: 408
		// (get) Token: 0x0600089A RID: 2202 RVA: 0x00029027 File Offset: 0x00027227
		// (set) Token: 0x0600089B RID: 2203 RVA: 0x0002902F File Offset: 0x0002722F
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
		// Token: 0x17000199 RID: 409
		// (get) Token: 0x0600089C RID: 2204 RVA: 0x00029038 File Offset: 0x00027238
		// (set) Token: 0x0600089D RID: 2205 RVA: 0x00029040 File Offset: 0x00027240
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
		// Token: 0x1700019A RID: 410
		// (get) Token: 0x0600089E RID: 2206 RVA: 0x00029049 File Offset: 0x00027249
		// (set) Token: 0x0600089F RID: 2207 RVA: 0x00029051 File Offset: 0x00027251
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
		// Token: 0x1700019B RID: 411
		// (get) Token: 0x060008A0 RID: 2208 RVA: 0x0002905A File Offset: 0x0002725A
		// (set) Token: 0x060008A1 RID: 2209 RVA: 0x00029062 File Offset: 0x00027262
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
		// Token: 0x1700019C RID: 412
		// (get) Token: 0x060008A2 RID: 2210 RVA: 0x0002906B File Offset: 0x0002726B
		// (set) Token: 0x060008A3 RID: 2211 RVA: 0x00029073 File Offset: 0x00027273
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
		/// Gets or sets the where field.
		/// </summary>
		/// <value>The where field.</value>
		// Token: 0x1700019D RID: 413
		// (get) Token: 0x060008A4 RID: 2212 RVA: 0x0002907C File Offset: 0x0002727C
		// (set) Token: 0x060008A5 RID: 2213 RVA: 0x00029084 File Offset: 0x00027284
		public string WhereField
		{
			get
			{
				return this.whereField;
			}
			set
			{
				this.whereField = value;
			}
		}

		/// <summary>
		/// Gets or sets the where value.
		/// </summary>
		/// <value>The where value.</value>
		// Token: 0x1700019E RID: 414
		// (get) Token: 0x060008A6 RID: 2214 RVA: 0x0002908D File Offset: 0x0002728D
		// (set) Token: 0x060008A7 RID: 2215 RVA: 0x00029095 File Offset: 0x00027295
		public string WhereValue
		{
			get
			{
				return this.whereValue;
			}
			set
			{
				this.whereValue = value;
			}
		}

		/// <summary>
		/// Handles the <see cref="E:System.Web.UI.Control.Init" /> event.
		/// </summary>
		/// <param name="e">An <see cref="T:System.EventArgs" /> object that contains the event data.</param>
		// Token: 0x060008A8 RID: 2216 RVA: 0x000290A0 File Offset: 0x000272A0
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
				if (!string.IsNullOrEmpty(this.WhereField))
				{
					sqlQuery.Where(this.WhereField).IsEqualTo(this.WhereValue);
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
				if (!string.IsNullOrEmpty(this.SelectedValue))
				{
					foreach (object obj in this.Items)
					{
						ListItem listItem = (ListItem)obj;
						if (Utility.IsMatch(listItem.Value, this.SelectedValue))
						{
							listItem.Selected = true;
							break;
						}
					}
				}
			}
		}

		// Token: 0x040003AD RID: 941
		private string orderField = string.Empty;

		// Token: 0x040003AE RID: 942
		private string promptText = "--Please Select--";

		// Token: 0x040003AF RID: 943
		private string promptValue = string.Empty;

		// Token: 0x040003B0 RID: 944
		private string providerName = string.Empty;

		// Token: 0x040003B1 RID: 945
		private bool showPrompt;

		// Token: 0x040003B2 RID: 946
		private string tableName = string.Empty;

		// Token: 0x040003B3 RID: 947
		private string textField = string.Empty;

		// Token: 0x040003B4 RID: 948
		private string valueField = string.Empty;

		// Token: 0x040003B5 RID: 949
		private string whereField = string.Empty;

		// Token: 0x040003B6 RID: 950
		private string whereValue = string.Empty;
	}
}
