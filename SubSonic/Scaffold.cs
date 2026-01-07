using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Common;
using System.Drawing;
using System.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using SubSonic.Utilities;

namespace SubSonic
{
	// Token: 0x02000096 RID: 150
	public class Scaffold : Control, INamingContainer
	{
		/// <summary>
		/// Gets or sets the name of the provider.
		/// </summary>
		/// <value>The name of the provider.</value>
		// Token: 0x1700016E RID: 366
		// (get) Token: 0x0600082A RID: 2090 RVA: 0x000260B6 File Offset: 0x000242B6
		// (set) Token: 0x0600082B RID: 2091 RVA: 0x000260BE File Offset: 0x000242BE
		[Bindable(true)]
		[Category("Data")]
		[DefaultValue("")]
		public string ProviderName
		{
			get
			{
				return this._providerName;
			}
			set
			{
				this._providerName = value;
			}
		}

		/// <summary>
		/// Gets or sets the primary key value.
		/// </summary>
		/// <value>The primary key value.</value>
		// Token: 0x1700016F RID: 367
		// (get) Token: 0x0600082C RID: 2092 RVA: 0x000260C7 File Offset: 0x000242C7
		// (set) Token: 0x0600082D RID: 2093 RVA: 0x000260DE File Offset: 0x000242DE
		[Browsable(false)]
		public string PrimaryKeyValue
		{
			get
			{
				return (string)this.ViewState["PRIMARY_KEY_VALUE"];
			}
			protected set
			{
				this.ViewState["PRIMARY_KEY_VALUE"] = value;
			}
		}

		/// <summary>
		/// Gets primary key value.
		/// </summary>
		// Token: 0x17000170 RID: 368
		// (get) Token: 0x0600082E RID: 2094 RVA: 0x000260F4 File Offset: 0x000242F4
		[Browsable(false)]
		public string PrimaryKeyControlValue
		{
			get
			{
				if (this.TableSchema.PrimaryKey.AutoIncrement || this.TableSchema.PrimaryKey.DataType == DbType.Guid)
				{
					return ((Label)this.FindControl("pkID" + this.TableSchema.PrimaryKey.ColumnName)).Text;
				}
				return ((TextBox)this.FindControl("pkID" + this.TableSchema.PrimaryKey.ColumnName)).Text;
			}
		}

		/// <summary>
		/// Gets or sets the name of the table.
		/// </summary>
		/// <value>The name of the table.</value>
		// Token: 0x17000171 RID: 369
		// (get) Token: 0x0600082F RID: 2095 RVA: 0x0002617C File Offset: 0x0002437C
		// (set) Token: 0x06000830 RID: 2096 RVA: 0x00026184 File Offset: 0x00024384
		[Bindable(true)]
		[Category("Data")]
		[DefaultValue("")]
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
		/// Gets the grid view.
		/// </summary>
		/// <value>The grid view.</value>
		// Token: 0x17000172 RID: 370
		// (get) Token: 0x06000831 RID: 2097 RVA: 0x0002618D File Offset: 0x0002438D
		public GridView GridView
		{
			get
			{
				return this.grid;
			}
		}

		/// <summary>
		/// Gets or sets the delete confirm.
		/// </summary>
		/// <value>The delete confirm.</value>
		// Token: 0x17000173 RID: 371
		// (get) Token: 0x06000832 RID: 2098 RVA: 0x00026195 File Offset: 0x00024395
		// (set) Token: 0x06000833 RID: 2099 RVA: 0x0002619D File Offset: 0x0002439D
		[DefaultValue("Delete this record? This action cannot be undone...")]
		[Category("Behavior")]
		[Bindable(true)]
		public string DeleteConfirm
		{
			get
			{
				return this.deleteConfirm;
			}
			set
			{
				this.deleteConfirm = value;
			}
		}

		/// <summary>
		/// Whether to show the list view on save.
		/// </summary>
		// Token: 0x17000174 RID: 372
		// (get) Token: 0x06000834 RID: 2100 RVA: 0x000261A6 File Offset: 0x000243A6
		// (set) Token: 0x06000835 RID: 2101 RVA: 0x000261AE File Offset: 0x000243AE
		[Category("Data")]
		[Bindable(true)]
		[DefaultValue(true)]
		public bool ReturnOnSave
		{
			get
			{
				return this._returnOnSave;
			}
			set
			{
				this._returnOnSave = value;
			}
		}

		/// <summary>
		/// Sets the hidden editor columns.
		/// </summary>
		/// <value>The hidden editor columns.</value>
		// Token: 0x17000175 RID: 373
		// (set) Token: 0x06000836 RID: 2102 RVA: 0x000261B8 File Offset: 0x000243B8
		[DefaultValue("")]
		[Description("A comma delimited list of column names which are not displayed in the Editor.")]
		[Bindable(true)]
		[Category("Data")]
		public string HiddenEditorColumns
		{
			set
			{
				this.listHiddenEditorColumns.Clear();
				foreach (string text in Utility.Split(value))
				{
					this.listHiddenEditorColumns.Add(text.ToLower());
				}
			}
		}

		/// <summary>
		/// Sets the hidden grid columns.
		/// </summary>
		/// <value>The hidden grid columns.</value>
		// Token: 0x17000176 RID: 374
		// (set) Token: 0x06000837 RID: 2103 RVA: 0x000261FC File Offset: 0x000243FC
		[Category("Data")]
		[DefaultValue("")]
		[Bindable(true)]
		[Description("A comma delimited list of column names which will not be displayed in the GridView.")]
		public string HiddenGridColumns
		{
			set
			{
				this.listHiddenGridColumns.Clear();
				foreach (string text in Utility.Split(value))
				{
					this.listHiddenGridColumns.Add(text.ToLower());
				}
			}
		}

		/// <summary>
		/// Sets the read only columns.
		/// </summary>
		/// <value>The read only columns.</value>
		// Token: 0x17000177 RID: 375
		// (set) Token: 0x06000838 RID: 2104 RVA: 0x00026240 File Offset: 0x00024440
		[DefaultValue("")]
		[Bindable(true)]
		[Category("Data")]
		[Description("A comma delimited list of column names which are read only.")]
		public string ReadOnlyColumns
		{
			set
			{
				this.listReadOnlyColumns.Clear();
				foreach (string text in Utility.Split(value))
				{
					this.listReadOnlyColumns.Add(text.ToLower());
				}
			}
		}

		/// <summary>
		/// Gets or sets the where expression.
		/// </summary>
		/// <value>The where expression.</value>
		// Token: 0x17000178 RID: 376
		// (get) Token: 0x06000839 RID: 2105 RVA: 0x00026282 File Offset: 0x00024482
		// (set) Token: 0x0600083A RID: 2106 RVA: 0x0002628A File Offset: 0x0002448A
		[Category("Data")]
		[Bindable(true)]
		[Description("An expression which allows filtering the rows which are displayed.")]
		[DefaultValue("")]
		public string WhereExpression
		{
			get
			{
				return this._whereExpression;
			}
			set
			{
				this._whereExpression = value;
			}
		}

		/// <summary>
		/// Gets or sets the where collection.
		/// </summary>
		/// <value>The where collection.</value>
		// Token: 0x17000179 RID: 377
		// (get) Token: 0x0600083B RID: 2107 RVA: 0x00026293 File Offset: 0x00024493
		// (set) Token: 0x0600083C RID: 2108 RVA: 0x0002629B File Offset: 0x0002449B
		[Browsable(false)]
		public List<Where> WhereCollection
		{
			get
			{
				return this._whereCollection;
			}
			set
			{
				this._whereCollection = value;
			}
		}

		/// <summary>
		/// Gets or sets the many to many map.
		/// </summary>
		/// <value>The many to many map.</value>
		// Token: 0x1700017A RID: 378
		// (get) Token: 0x0600083D RID: 2109 RVA: 0x000262A4 File Offset: 0x000244A4
		// (set) Token: 0x0600083E RID: 2110 RVA: 0x000262AC File Offset: 0x000244AC
		[Category("Data")]
		[DefaultValue("")]
		[Bindable(true)]
		public string ManyToManyMap
		{
			get
			{
				return this._manyToManyMap;
			}
			set
			{
				this._manyToManyMap = value.Trim().Replace(" ", string.Empty);
			}
		}

		// Token: 0x1700017B RID: 379
		// (get) Token: 0x0600083F RID: 2111 RVA: 0x000262CC File Offset: 0x000244CC
		private TableSchema.ManyToManyRelationshipCollection ManyToManyCollection
		{
			get
			{
				TableSchema.ManyToManyRelationshipCollection manyToManys = this.TableSchema.ManyToManys;
				if (!string.IsNullOrEmpty(this.ManyToManyMap))
				{
					string[] array = this.ManyToManyMap.Split(new char[]
					{
						','
					}, StringSplitOptions.RemoveEmptyEntries);
					for (int i = manyToManys.Count - 1; i >= 0; i--)
					{
						bool flag = false;
						foreach (string stringA in array)
						{
							if (Utility.IsMatch(stringA, manyToManys[i].MapTableName))
							{
								flag = true;
								break;
							}
						}
						if (!flag)
						{
							manyToManys.Remove(manyToManys[i]);
						}
					}
				}
				else if (!this.AutoGenerateManyToMany)
				{
					manyToManys.Clear();
				}
				return manyToManys;
			}
		}

		/// <summary>
		/// Whether or not the scaffold should detect and automatically generate Many to Many maps for tables automatically.
		/// </summary>
		/// <value>
		/// 	<c>true</c> if it should automatically generate Many to Many maps; otherwise, <c>false</c>.
		/// </value>
		// Token: 0x1700017C RID: 380
		// (get) Token: 0x06000840 RID: 2112 RVA: 0x0002637C File Offset: 0x0002457C
		// (set) Token: 0x06000841 RID: 2113 RVA: 0x00026384 File Offset: 0x00024584
		[Category("Data")]
		[DefaultValue("True")]
		[Bindable(true)]
		public bool AutoGenerateManyToMany
		{
			get
			{
				return this._autoGenerateM2M;
			}
			set
			{
				this._autoGenerateM2M = value;
			}
		}

		/// <summary>
		/// Gets a value indicating whether this instance can create.
		/// </summary>
		/// <value>
		/// 	<c>true</c> if this instance can create; otherwise, <c>false</c>.
		/// </value>
		// Token: 0x1700017D RID: 381
		// (get) Token: 0x06000842 RID: 2114 RVA: 0x0002638D File Offset: 0x0002458D
		public bool CanCreate
		{
			get
			{
				return this.listReadOnlyColumns.Count == 0;
			}
		}

		/// <summary>
		/// Gets a value indicating whether this instance can delete.
		/// </summary>
		/// <value>
		/// 	<c>true</c> if this instance can delete; otherwise, <c>false</c>.
		/// </value>
		// Token: 0x1700017E RID: 382
		// (get) Token: 0x06000843 RID: 2115 RVA: 0x0002639D File Offset: 0x0002459D
		public bool CanDelete
		{
			get
			{
				return this.listReadOnlyColumns.Count == 0;
			}
		}

		/// <summary>
		/// Gets or sets the CSS class.
		/// </summary>
		/// <value>The CSS class.</value>
		// Token: 0x1700017F RID: 383
		// (get) Token: 0x06000844 RID: 2116 RVA: 0x000263AD File Offset: 0x000245AD
		// (set) Token: 0x06000845 RID: 2117 RVA: 0x000263BA File Offset: 0x000245BA
		[Bindable(true)]
		[Category("Display")]
		[DefaultValue("scaffoldWrapper")]
		[Description("Sets the CSS class for the div surrounding the scaffold.")]
		public string CssClass
		{
			get
			{
				return this.surroundingPanel.CssClass;
			}
			set
			{
				this.surroundingPanel.CssClass = value;
			}
		}

		/// <summary>
		/// Gets or sets the grid view skin ID.
		/// </summary>
		/// <value>The grid view skin ID.</value>
		// Token: 0x17000180 RID: 384
		// (get) Token: 0x06000846 RID: 2118 RVA: 0x000263C8 File Offset: 0x000245C8
		// (set) Token: 0x06000847 RID: 2119 RVA: 0x000263D5 File Offset: 0x000245D5
		[Bindable(true)]
		[DefaultValue("scaffold")]
		[Description("Sets the skin for GridView.")]
		[Category("Display")]
		public string GridViewSkinID
		{
			get
			{
				return this.grid.SkinID;
			}
			set
			{
				this.grid.SkinID = value;
			}
		}

		/// <summary>
		/// Gets or sets the edit table CSS class.
		/// </summary>
		/// <value>The edit table CSS class.</value>
		// Token: 0x17000181 RID: 385
		// (get) Token: 0x06000848 RID: 2120 RVA: 0x000263E3 File Offset: 0x000245E3
		// (set) Token: 0x06000849 RID: 2121 RVA: 0x000263EB File Offset: 0x000245EB
		[Description("Sets the CSS class used by the HTML table in the edit form.")]
		[DefaultValue("scaffoldEditTable")]
		[Category("Display")]
		[Bindable(true)]
		public string EditTableCssClass
		{
			get
			{
				return this._editTableCssClass;
			}
			set
			{
				this._editTableCssClass = value;
			}
		}

		/// <summary>
		/// Gets or sets the edit table item CSS class.
		/// </summary>
		/// <value>The edit table item CSS class.</value>
		// Token: 0x17000182 RID: 386
		// (get) Token: 0x0600084A RID: 2122 RVA: 0x000263F4 File Offset: 0x000245F4
		// (set) Token: 0x0600084B RID: 2123 RVA: 0x000263FC File Offset: 0x000245FC
		[Bindable(true)]
		[DefaultValue("scaffoldEditItem")]
		[Category("Display")]
		[Description("Sets the CSS class used by editable form field elements in the edit form.")]
		public string EditTableItemCssClass
		{
			get
			{
				return this._editTableItemCssClass;
			}
			set
			{
				this._editTableItemCssClass = value;
			}
		}

		/// <summary>
		/// Gets or sets the edit table label CSS class.
		/// </summary>
		/// <value>The edit table label CSS class.</value>
		// Token: 0x17000183 RID: 387
		// (get) Token: 0x0600084C RID: 2124 RVA: 0x00026405 File Offset: 0x00024605
		// (set) Token: 0x0600084D RID: 2125 RVA: 0x0002640D File Offset: 0x0002460D
		[Bindable(true)]
		[Category("Display")]
		[Description("Sets the CSS class used by the table label in the edit form.")]
		[DefaultValue("scaffoldEditTableLabel")]
		public string EditTableLabelCssClass
		{
			get
			{
				return this._editTableLabelCssClass;
			}
			set
			{
				this._editTableLabelCssClass = value;
			}
		}

		/// <summary>
		/// Gets or sets the button CSS class.
		/// </summary>
		/// <value>The button CSS class.</value>
		// Token: 0x17000184 RID: 388
		// (get) Token: 0x0600084E RID: 2126 RVA: 0x00026416 File Offset: 0x00024616
		// (set) Token: 0x0600084F RID: 2127 RVA: 0x0002641E File Offset: 0x0002461E
		[Bindable(true)]
		[Category("Display")]
		[Description("Sets the CSS class used by all buttons.")]
		[DefaultValue("scaffoldButton")]
		public string ButtonCssClass
		{
			get
			{
				return this._buttonCssClass;
			}
			set
			{
				this._buttonCssClass = value;
			}
		}

		/// <summary>
		/// Gets or Sets the CSS class used by all TextBox elements in the edit form.
		/// </summary>
		/// <value>The text box CSS class.</value>
		// Token: 0x17000185 RID: 389
		// (get) Token: 0x06000850 RID: 2128 RVA: 0x00026427 File Offset: 0x00024627
		// (set) Token: 0x06000851 RID: 2129 RVA: 0x0002642F File Offset: 0x0002462F
		[Description("Gets or Sets the CSS class used by all TextBox elements in the edit form.")]
		[DefaultValue("scaffoldTextBox")]
		[Category("Display")]
		[Bindable(true)]
		public string TextBoxCssClass
		{
			get
			{
				return this._textBoxCssClass;
			}
			set
			{
				this._textBoxCssClass = value;
			}
		}

		/// <summary>
		/// Gets or Sets the CSS class used by all CheckBox elements in the edit form.
		/// </summary>
		/// <value>The text box CSS class.</value>
		// Token: 0x17000186 RID: 390
		// (get) Token: 0x06000852 RID: 2130 RVA: 0x00026438 File Offset: 0x00024638
		// (set) Token: 0x06000853 RID: 2131 RVA: 0x00026440 File Offset: 0x00024640
		[Category("Display")]
		[DefaultValue("scaffoldCheckBox")]
		[Description("Gets or Sets the CSS class used by all CheckBox elements in the edit form.")]
		[Bindable(true)]
		public string CheckBoxCssClass
		{
			get
			{
				return this._checkBoxCssClass;
			}
			set
			{
				this._checkBoxCssClass = value;
			}
		}

		/// <summary>
		/// Gets or Sets the CSS class used by all DropDown elements in the edit form.
		/// </summary>
		/// <value>The text box CSS class.</value>
		// Token: 0x17000187 RID: 391
		// (get) Token: 0x06000854 RID: 2132 RVA: 0x00026449 File Offset: 0x00024649
		// (set) Token: 0x06000855 RID: 2133 RVA: 0x00026451 File Offset: 0x00024651
		[Bindable(true)]
		[Description("Gets or Sets the CSS class used by all DropDown elements in the edit form.")]
		[DefaultValue("scaffoldTextBox")]
		[Category("Display")]
		public string DropDownCssClass
		{
			get
			{
				return this._dropDownCssClass;
			}
			set
			{
				this._dropDownCssClass = value;
			}
		}

		/// <summary>
		/// Gets or sets the edit table item caption cell CSS class.
		/// </summary>
		/// <value>The edit table item caption cell CSS class.</value>
		// Token: 0x17000188 RID: 392
		// (get) Token: 0x06000856 RID: 2134 RVA: 0x0002645A File Offset: 0x0002465A
		// (set) Token: 0x06000857 RID: 2135 RVA: 0x00026462 File Offset: 0x00024662
		[Description("Sets the CSS class used by the table cell surrounding edit item captions in the edit form.")]
		[DefaultValue("scaffoldEditItemCaption")]
		[Bindable(true)]
		[Category("Display")]
		public string EditTableItemCaptionCellCssClass
		{
			get
			{
				return this._editTableItemCaptionCellCssClass;
			}
			set
			{
				this._editTableItemCaptionCellCssClass = value;
			}
		}

		/// <summary>
		/// Whether or not the Scaffold should emit it's default embedded style sheet at runtime.
		/// </summary>
		/// <value><c>true</c> if [use embedded styles]; otherwise, <c>false</c>.</value>
		// Token: 0x17000189 RID: 393
		// (get) Token: 0x06000858 RID: 2136 RVA: 0x0002646B File Offset: 0x0002466B
		// (set) Token: 0x06000859 RID: 2137 RVA: 0x00026473 File Offset: 0x00024673
		[Bindable(true)]
		[Category("Display")]
		[DefaultValue(false)]
		[Description("Whether or not the Scaffold should emit it's default embedded style sheet at runtime.")]
		public bool UseEmbeddedStyles
		{
			get
			{
				return this._useEmbeddedStyles;
			}
			set
			{
				this._useEmbeddedStyles = value;
			}
		}

		/// <summary>
		/// Gets or sets a value indicating whether [show scaffold caption].
		/// </summary>
		/// <value><c>true</c> if [show scaffold caption]; otherwise, <c>false</c>.</value>
		// Token: 0x1700018A RID: 394
		// (get) Token: 0x0600085A RID: 2138 RVA: 0x0002647C File Offset: 0x0002467C
		// (set) Token: 0x0600085B RID: 2139 RVA: 0x00026484 File Offset: 0x00024684
		[Category("Display")]
		[Bindable(true)]
		[Description("If true, a scaffold caption will be shown")]
		public bool ShowScaffoldCaption
		{
			get
			{
				return this._showScaffoldCaption;
			}
			set
			{
				this._showScaffoldCaption = value;
			}
		}

		/// <summary>
		/// Gets or sets the mode.
		/// </summary>
		/// <value>The mode.</value>
		// Token: 0x1700018B RID: 395
		// (get) Token: 0x0600085C RID: 2140 RVA: 0x0002648D File Offset: 0x0002468D
		// (set) Token: 0x0600085D RID: 2141 RVA: 0x000264CC File Offset: 0x000246CC
		public Scaffold.ScaffoldMode Mode
		{
			get
			{
				if (this.ViewState["SCAFFOLD_MODE"] == null)
				{
					this.ViewState["SCAFFOLD_MODE"] = Scaffold.ScaffoldMode.List;
				}
				return (Scaffold.ScaffoldMode)this.ViewState["SCAFFOLD_MODE"];
			}
			protected set
			{
				this.ViewState["SCAFFOLD_MODE"] = value;
			}
		}

		/// <summary>
		/// Gets or sets the type of the scaffold.
		/// </summary>
		/// <value>The type of the scaffold.</value>
		// Token: 0x1700018C RID: 396
		// (get) Token: 0x0600085E RID: 2142 RVA: 0x000264E4 File Offset: 0x000246E4
		// (set) Token: 0x0600085F RID: 2143 RVA: 0x00026523 File Offset: 0x00024723
		public Scaffold.ScaffoldTypeEnum ScaffoldType
		{
			get
			{
				if (this.ViewState["SCAFFOLD_TYPE"] == null)
				{
					this.ViewState["SCAFFOLD_TYPE"] = Scaffold.ScaffoldTypeEnum.Normal;
				}
				return (Scaffold.ScaffoldTypeEnum)this.ViewState["SCAFFOLD_TYPE"];
			}
			set
			{
				this.ViewState["SCAFFOLD_TYPE"] = value;
			}
		}

		/// <summary>
		/// Gets the table schema.
		/// </summary>
		/// <value>The table schema.</value>
		// Token: 0x1700018D RID: 397
		// (get) Token: 0x06000860 RID: 2144 RVA: 0x0002653B File Offset: 0x0002473B
		protected TableSchema.Table TableSchema
		{
			get
			{
				return this.activeTableSchema;
			}
		}

		/// <summary>
		/// Raises the <see cref="E:System.Web.UI.Control.PreRender" /> event.
		/// </summary>
		/// <param name="e">An <see cref="T:System.EventArgs" /> object that contains the event data.</param>
		// Token: 0x06000861 RID: 2145 RVA: 0x00026544 File Offset: 0x00024744
		protected override void OnPreRender(EventArgs e)
		{
			WebUIHelper.EmitClientScripts(this.Page);
			if (this.UseEmbeddedStyles)
			{
				this.grid.CssClass = "scaffoldGrid";
				this.grid.CellPadding = 3;
				this.grid.GridLines = GridLines.Both;
				this.grid.BorderColor = Color.FromArgb(220, 220, 220);
				this.grid.FooterStyle.BackColor = Color.FromArgb(204, 204, 204);
				this.grid.RowStyle.BackColor = Color.FromArgb(238, 238, 238);
				this.grid.AlternatingRowStyle.BackColor = Color.FromArgb(255, 255, 255);
				this.grid.PagerStyle.BackColor = Color.FromArgb(153, 153, 153);
				this.grid.HeaderStyle.BackColor = Color.FromArgb(220, 220, 220);
				this.grid.HeaderStyle.Font.Bold = true;
				string webResourceUrl = this.Page.ClientScript.GetWebResourceUrl(base.GetType(), "SubSonic.Controls.Resources.Scaffold.css");
				this.Page.Header.Controls.Add(new LiteralControl(string.Format("<link rel='stylesheet' text='text/css' href='{0}' />", webResourceUrl)));
			}
			base.OnPreRender(e);
		}

		/// <summary>
		/// Called by the ASP.NET page framework to notify server controls that use composition-based implementation to create any child controls they contain in preparation for posting back or rendering.
		/// </summary>
		// Token: 0x06000862 RID: 2146 RVA: 0x000266C0 File Offset: 0x000248C0
		protected override void CreateChildControls()
		{
			this.surroundingPanel.ID = "pnlSurround";
			this.Controls.Add(this.surroundingPanel);
			this.surroundingPanel.Controls.Clear();
			Label label = new Label();
			label.ID = "lblTitle";
			this.surroundingPanel.Controls.Add(label);
			label.Visible = true;
			if (string.IsNullOrEmpty(this.TableName) && this.ScaffoldType == Scaffold.ScaffoldTypeEnum.Normal)
			{
				label.Text = "No <strong>TableName</strong> was specified. Please set this property, or set <strong>ScaffoldType</strong> to 'Auto'.";
				return;
			}
			if (this.ScaffoldType == Scaffold.ScaffoldTypeEnum.Normal)
			{
				this.activeTableSchema = DataService.GetSchema(this.TableName, this.ProviderName, TableType.Table);
			}
			if (this.ScaffoldType == Scaffold.ScaffoldTypeEnum.Normal && (this.activeTableSchema == null || this.activeTableSchema.PrimaryKey == null))
			{
				label.Text = ((this.activeTableSchema == null) ? "No table was located with the <strong>TableName</strong> specified. Please change the property, or set <strong>ScaffoldType</strong> to 'Auto'." : "The specified table does not contain a primary key, a requirement for use of the scaffolds, and much of SubSonic.");
				return;
			}
			label.Visible = this.ShowScaffoldCaption;
			Panel panel = new Panel();
			panel.ID = "pnlButtons";
			this.surroundingPanel.Controls.Add(panel);
			this.btnAdd.ID = "btnAdd";
			panel.Controls.Add(this.btnAdd);
			this.btnSave.ID = "btnSave";
			panel.Controls.Add(this.btnSave);
			this.btnCancel.ID = "btnCancel";
			panel.Controls.Add(this.btnCancel);
			this.btnDelete.ID = "btnDelete";
			panel.Controls.Add(this.btnDelete);
			foreach (object obj in panel.Controls)
			{
				Button control = (Button)obj;
				Scaffold.ApplyCssClass(control, this.ButtonCssClass);
			}
			this.btnDelete.OnClientClick = "return CheckDelete();";
			this.btnSave.Text = "Save";
			this.btnDelete.Text = "Delete";
			this.btnCancel.Text = "Return";
			this.btnAdd.Text = "Add";
			this.btnAdd.Click += this.btnAdd_Click;
			this.btnSave.Click += this.btnSave_Click;
			this.btnCancel.Click += this.btnCancel_Click;
			this.btnDelete.Click += this.btnDelete_Click;
			this.btnDelete.Visible = this.CanDelete;
			bool flag = this.Mode == Scaffold.ScaffoldMode.Add;
			bool flag2 = this.Mode == Scaffold.ScaffoldMode.Edit;
			bool flag3 = this.Mode == Scaffold.ScaffoldMode.List;
			if (this.ScaffoldType == Scaffold.ScaffoldTypeEnum.Auto)
			{
				Panel panel2 = new Panel();
				panel2.ID = "pnlNavigator";
				this.surroundingPanel.Controls.Add(panel2);
				panel2.Controls.Clear();
				if (DataService.Providers != null)
				{
					panel2.Attributes.Add("style", "float:left");
					panel2.Controls.Add(new LiteralControl("<div style=\"margin-top:10px\">Provider</div><div>"));
					this.ddlProviders.ID = "ddlProviders";
					panel2.Controls.Add(this.ddlProviders);
					Scaffold.ApplyCssClass(this.ddlProviders, this.DropDownCssClass);
					this.PopulateProviderList();
					this.ddlProviders.AutoPostBack = true;
					this.ddlProviders.SelectedIndexChanged += this.ddlProviders_SelectedIndexChanged;
					this.ProviderName = this.ddlProviders.SelectedValue;
					panel2.Controls.Add(new LiteralControl("</div><div style=\"margin-top:10px\">Table</div><div>"));
					this.ddlTables.ID = "ddlTables";
					panel2.Controls.Add(this.ddlTables);
					Scaffold.ApplyCssClass(this.ddlTables, this.DropDownCssClass);
					this.PopulateTableList();
					this.ddlTables.AutoPostBack = true;
					this.ddlTables.SelectedIndexChanged += this.ddlTables_SelectedIndexChanged;
					panel2.Controls.Add(new LiteralControl("</div>"));
					this.activeTableSchema = DataService.GetSchema(this.ddlTables.SelectedValue, this.ProviderName);
				}
				panel2.Visible = flag3;
			}
			Panel panel3 = new Panel();
			panel3.ID = "pnlEditor";
			this.surroundingPanel.Controls.Add(panel3);
			this.CreateEditor(panel3, flag2);
			Panel panel4 = new Panel();
			panel4.ID = "pnlGrid";
			this.surroundingPanel.Controls.Add(panel4);
			this.grid.ID = "grid";
			panel4.Controls.Add(this.grid);
			this.grid.Sorting += this.grid_Sorting;
			this.grid.RowEditing += this.grid_RowEditing;
			this.grid.AllowSorting = true;
			this.btnAdd.Visible = false;
			if (flag3)
			{
				this.btnAdd.Visible = this.CanCreate;
				panel3.Visible = false;
				panel4.Visible = true;
				this.btnSave.Visible = false;
				this.btnCancel.Visible = false;
				this.btnDelete.Visible = false;
				this.BindGrid(string.Empty);
			}
			if (flag2)
			{
				panel3.Visible = true;
				panel4.Visible = false;
				this.BindEditor(this.TableSchema, this.PrimaryKeyValue);
				this.btnSave.Visible = true;
				this.btnCancel.Visible = true;
				this.btnDelete.Visible = this.CanDelete;
			}
			if (flag)
			{
				panel3.Visible = true;
				panel4.Visible = false;
				this.btnSave.Visible = true;
				this.btnCancel.Visible = true;
				this.btnDelete.Visible = false;
				label.Visible = !this.ShowScaffoldCaption;
			}
			label.Text = string.Format("<h2>{0} Admin</h2>", this.TableSchema.DisplayName);
			Label label2 = new Label();
			label2.ID = "lblMessage";
			this.surroundingPanel.Controls.Add(label2);
			this.lblSorter.Text = string.Empty;
			this.surroundingPanel.Controls.Add(this.lblSorter);
			this.ViewState["SCAFFOLD_MODE"] = this.Mode;
			if (this.Mode != Scaffold.ScaffoldMode.Edit)
			{
				this.PrimaryKeyValue = string.Empty;
			}
		}

		/// <summary>
		/// Handles the SelectedIndexChanged event of the ddlTables control.
		/// </summary>
		/// <param name="sender">The source of the event.</param>
		/// <param name="e">The <see cref="T:System.EventArgs" /> instance containing the event data.</param>
		// Token: 0x06000863 RID: 2147 RVA: 0x00026D50 File Offset: 0x00024F50
		protected void ddlTables_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.CreateChildControls();
		}

		/// <summary>
		/// Handles the SelectedIndexChanged event of the ddlProviders control.
		/// </summary>
		/// <param name="sender">The source of the event.</param>
		/// <param name="e">The <see cref="T:System.EventArgs" /> instance containing the event data.</param>
		// Token: 0x06000864 RID: 2148 RVA: 0x00026D58 File Offset: 0x00024F58
		protected void ddlProviders_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.ddlTables.Items.Clear();
			this.CreateChildControls();
		}

		// Token: 0x06000865 RID: 2149 RVA: 0x00026D70 File Offset: 0x00024F70
		private void PopulateProviderList()
		{
			if (this.ddlProviders.Items.Count == 0)
			{
				foreach (object obj in DataService.Providers)
				{
					DataProvider dataProvider = (DataProvider)obj;
					this.ddlProviders.Items.Add(dataProvider.Name);
				}
			}
		}

		// Token: 0x06000866 RID: 2150 RVA: 0x00026DEC File Offset: 0x00024FEC
		private void PopulateTableList()
		{
			if (this.ddlTables.Items.Count == 0 && !string.IsNullOrEmpty(this.ProviderName))
			{
				TableSchema.Table[] tables = DataService.GetTables(this.ProviderName);
				foreach (TableSchema.Table table in tables)
				{
					if (CodeService.ShouldGenerate(table) && table.PrimaryKey != null && table.PrimaryKeys.Length > 0)
					{
						ListItem item = new ListItem(table.ClassName, table.Name);
						this.ddlTables.Items.Add(item);
					}
				}
			}
		}

		// Token: 0x06000867 RID: 2151 RVA: 0x00026E7C File Offset: 0x0002507C
		private static object TransformBooleanAndDateValues(object oVal, DbType dataType)
		{
			if (oVal != DBNull.Value && oVal != null)
			{
				if (dataType == DbType.Boolean)
				{
					if (Utility.IsMatch(oVal.ToString(), bool.FalseString))
					{
						oVal = 0;
					}
					else if (Utility.IsMatch(oVal.ToString(), bool.TrueString))
					{
						oVal = 1;
					}
				}
				else if (dataType == DbType.DateTime)
				{
					oVal = Convert.ToDateTime(oVal);
				}
			}
			return oVal;
		}

		/// <summary>
		/// Builds the update SQL.
		/// </summary>
		/// <returns></returns>
		// Token: 0x06000868 RID: 2152 RVA: 0x00026EE4 File Offset: 0x000250E4
		protected void UpdateRecord(string primaryKeyValue)
		{
			Update update = new Update(this.TableSchema);
			foreach (TableSchema.TableColumn tableColumn in this.TableSchema.Columns)
			{
				if (tableColumn.DataType != DbType.Binary && Utility.IsWritableColumn(tableColumn))
				{
					Control control = this.FindControl(tableColumn.IsPrimaryKey ? ("pkID" + tableColumn.ColumnName) : tableColumn.ColumnName);
					if (control != null)
					{
						object obj = Utility.GetDefaultControlValue(tableColumn, control, false, true);
						obj = Scaffold.TransformBooleanAndDateValues(obj, tableColumn.DataType);
						update.Set(tableColumn).EqualTo(obj);
					}
				}
			}
			update.Where(this.TableSchema.PrimaryKey).IsEqualTo(primaryKeyValue);
			update.Execute();
		}

		/// <summary>
		/// Builds the insert SQL.
		/// </summary>
		/// <returns></returns>
		// Token: 0x06000869 RID: 2153 RVA: 0x00026FC4 File Offset: 0x000251C4
		protected void InsertRecord()
		{
			Insert insert = new Insert(this.TableSchema, false);
			foreach (TableSchema.TableColumn tableColumn in this.TableSchema.Columns)
			{
				if (!tableColumn.AutoIncrement && !tableColumn.IsReadOnly)
				{
					Control control = this.FindControl(tableColumn.IsPrimaryKey ? ("pkID" + tableColumn.ColumnName) : tableColumn.ColumnName);
					if (control != null)
					{
						object obj = Utility.GetDefaultControlValue(tableColumn, control, true, true);
						bool flag = true;
						if (tableColumn.DataType == DbType.Guid)
						{
							if (!Utility.IsMatch(tableColumn.DefaultSetting, "DEFAULT"))
							{
								bool flag2 = Utility.IsMatch(obj.ToString(), Guid.Empty.ToString());
								if (tableColumn.IsNullable && flag2)
								{
									obj = null;
								}
								else if (tableColumn.IsPrimaryKey && flag2)
								{
									obj = Guid.NewGuid();
								}
							}
							else
							{
								obj = null;
								flag = false;
							}
						}
						else
						{
							obj = Scaffold.TransformBooleanAndDateValues(obj, tableColumn.DataType);
						}
						if (obj == null)
						{
							obj = DBNull.Value;
						}
						if (flag)
						{
							insert.Value(tableColumn, obj);
						}
					}
				}
			}
			insert.Execute();
		}

		/// <summary>
		/// Deletes the record.
		/// </summary>
		// Token: 0x0600086A RID: 2154 RVA: 0x00027110 File Offset: 0x00025310
		protected void DeleteRecord()
		{
			if (!this.CanDelete)
			{
				throw new SecurityException(string.Format("This row can not be deleted as it has {0} read-only fields", this.listReadOnlyColumns.Count));
			}
			SqlQuery sqlQuery = new Delete().From(this.TableSchema).Where(this.TableSchema.PrimaryKey).IsEqualTo(this.PrimaryKeyControlValue);
			sqlQuery.Execute();
		}

		/// <summary>
		/// Adds the row.
		/// </summary>
		/// <param name="htmlTable">The HTML table.</param>
		/// <param name="cellValue1">The cell value1.</param>
		/// <param name="control">The control.</param>
		// Token: 0x0600086B RID: 2155 RVA: 0x00027178 File Offset: 0x00025378
		protected void AddRow(HtmlTable htmlTable, string cellValue1, Control control)
		{
			HtmlTableRow htmlTableRow = new HtmlTableRow();
			htmlTable.Rows.Add(htmlTableRow);
			HtmlTableCell htmlTableCell = new HtmlTableCell();
			htmlTableRow.Cells.Add(htmlTableCell);
			Scaffold.ApplyCssClass(htmlTableCell, this.EditTableItemCaptionCellCssClass);
			htmlTableCell.InnerHtml = string.Format("<span style=\"font-weight:bold\">{0}</span>", cellValue1);
			HtmlTableCell htmlTableCell2 = new HtmlTableCell();
			htmlTableRow.Cells.Add(htmlTableCell2);
			Scaffold.ApplyCssClass(htmlTableCell2, this.EditTableItemCssClass);
			htmlTableCell2.Controls.Add(control);
		}

		/// <summary>
		/// Used to apply CSS class values to WebControls. Ensures that no empty classes are applied;
		/// </summary>
		/// <param name="control"></param>
		/// <param name="cssClass"></param>
		// Token: 0x0600086C RID: 2156 RVA: 0x000271F0 File Offset: 0x000253F0
		protected static void ApplyCssClass(WebControl control, string cssClass)
		{
			if (!string.IsNullOrEmpty(cssClass))
			{
				control.CssClass = cssClass;
			}
		}

		/// <summary>
		/// Used to apply class attribute to HtmlControls. Ensures that no empty classes are applied;
		/// </summary>
		/// <param name="control"></param>
		/// <param name="cssClass"></param>
		// Token: 0x0600086D RID: 2157 RVA: 0x00027201 File Offset: 0x00025401
		protected static void ApplyCssClass(HtmlControl control, string cssClass)
		{
			if (!string.IsNullOrEmpty(cssClass))
			{
				control.Attributes.Add("class", cssClass);
			}
		}

		/// <summary>
		/// Adds the row.
		/// </summary>
		/// <param name="table">The table.</param>
		/// <param name="text">The text.</param>
		/// <param name="colspan">The colspan.</param>
		// Token: 0x0600086E RID: 2158 RVA: 0x0002721C File Offset: 0x0002541C
		protected void AddRow(HtmlTable table, string text, int colspan)
		{
			HtmlTableRow htmlTableRow = new HtmlTableRow();
			table.Rows.Add(htmlTableRow);
			HtmlTableCell htmlTableCell = new HtmlTableCell();
			htmlTableRow.Cells.Add(htmlTableCell);
			Scaffold.ApplyCssClass(htmlTableCell, this.EditTableLabelCssClass);
			if (colspan > 0)
			{
				htmlTableCell.ColSpan = colspan;
			}
			htmlTableCell.InnerHtml = text;
		}

		/// <summary>
		/// Shows the message.
		/// </summary>
		/// <param name="message">The message.</param>
		// Token: 0x0600086F RID: 2159 RVA: 0x0002726C File Offset: 0x0002546C
		protected void ShowMessage(string message)
		{
			Label label = (Label)this.FindControl("lblMessage");
			if (label != null)
			{
				label.Text = string.Format("{0}<br/><span style=\"font-style:italic\">{1}</span>", message, this.TableSchema.Provider.Now);
			}
		}

		/// <summary>
		/// Gets the edit control.
		/// </summary>
		/// <param name="tableColumn">The table column.</param>
		/// <returns></returns>
		// Token: 0x06000870 RID: 2160 RVA: 0x000272B4 File Offset: 0x000254B4
		protected Control GetEditControl(TableSchema.TableColumn tableColumn)
		{
			WebControl webControl = null;
			string text = tableColumn.ColumnName.ToLower();
			if (tableColumn.IsPrimaryKey && this.FindControl("pkID" + tableColumn.ColumnName) == null)
			{
				if (tableColumn.AutoIncrement || tableColumn.DataType == DbType.Guid)
				{
					webControl = new Label();
				}
				else
				{
					webControl = new TextBox();
				}
				webControl.ID = "pkID" + tableColumn.ColumnName;
			}
			else
			{
				bool flag = false;
				if (tableColumn.IsForeignKey)
				{
					DropDownList dropDownList = new DropDownList();
					Scaffold.ApplyCssClass(dropDownList, this.DropDownCssClass);
					string foreignKeyTableName = tableColumn.ForeignKeyTableName;
					if (!string.IsNullOrEmpty(foreignKeyTableName))
					{
						flag = true;
						TableSchema.Table schema = DataService.GetSchema(foreignKeyTableName, this.ProviderName, TableType.Table);
						TableSchema.TableColumn displayTableColumn = Utility.GetDisplayTableColumn(schema);
						bool flag2 = Utility.GetEffectiveMaxLength(displayTableColumn) < 250;
						if (tableColumn.IsNullable)
						{
							ListItem item = new ListItem("(Not Specified)", string.Empty);
							dropDownList.Items.Add(item);
						}
						SqlQuery sqlQuery = new Select(schema.Provider, new string[]
						{
							schema.Columns[0].ColumnName,
							displayTableColumn.ColumnName
						}).From(schema);
						if (flag2)
						{
							sqlQuery.OrderAsc(new string[]
							{
								displayTableColumn.ColumnName
							});
						}
						using (IDataReader dataReader = sqlQuery.ExecuteReader())
						{
							while (dataReader.Read())
							{
								ListItem item2 = new ListItem(dataReader[1].ToString(), dataReader[0].ToString());
								dropDownList.Items.Add(item2);
							}
							dataReader.Close();
						}
						webControl = dropDownList;
					}
				}
				if (!flag)
				{
					switch (tableColumn.DataType)
					{
					case DbType.AnsiString:
					case DbType.Guid:
					case DbType.Object:
					case DbType.String:
					case DbType.AnsiStringFixedLength:
					case DbType.StringFixedLength:
					case DbType.Xml:
					{
						if (Utility.MatchesOne(text, new string[]
						{
							"CreatedBy",
							"ModifiedBy"
						}))
						{
							webControl = new Label();
							goto IL_37F;
						}
						TextBox textBox = new TextBox();
						if (Utility.GetEffectiveMaxLength(tableColumn) > 250)
						{
							textBox.TextMode = TextBoxMode.MultiLine;
							textBox.Columns = 60;
							textBox.Rows = 4;
						}
						else
						{
							textBox.Width = Unit.Pixel(250);
							if (text.EndsWith("guid", StringComparison.InvariantCultureIgnoreCase))
							{
								textBox.Text = Guid.NewGuid().ToString();
								textBox.Enabled = false;
							}
						}
						webControl = textBox;
						goto IL_37F;
					}
					case DbType.Binary:
						goto IL_37F;
					case DbType.Byte:
					case DbType.Currency:
					case DbType.Decimal:
					case DbType.Double:
					case DbType.Int16:
					case DbType.Int32:
					case DbType.Int64:
					case DbType.Single:
					case DbType.UInt16:
					case DbType.UInt32:
					case DbType.UInt64:
					case DbType.VarNumeric:
						webControl = new TextBox
						{
							Width = Unit.Pixel(50)
						};
						goto IL_37F;
					case DbType.Boolean:
					{
						CheckBox checkBox = new CheckBox();
						Scaffold.ApplyCssClass(checkBox, this.CheckBoxCssClass);
						if (Utility.IsMatch(text, "IsActive"))
						{
							checkBox.Checked = true;
						}
						if (Utility.MatchesOne(text, new string[]
						{
							"Deleted",
							"IsDeleted"
						}))
						{
							checkBox.Checked = false;
						}
						webControl = checkBox;
						goto IL_37F;
					}
					case DbType.Date:
					case DbType.DateTime:
					case DbType.Time:
						if (Utility.MatchesOne(text, new string[]
						{
							"ModifiedOn",
							"CreatedOn"
						}))
						{
							webControl = new Label();
							goto IL_37F;
						}
						webControl = new CalendarControl();
						goto IL_37F;
					}
					webControl = new TextBox();
				}
				IL_37F:
				if (webControl != null)
				{
					webControl.ID = tableColumn.ColumnName;
				}
			}
			if (webControl is TextBox)
			{
				TextBox textBox2 = (TextBox)webControl;
				Scaffold.ApplyCssClass(textBox2, this.TextBoxCssClass);
				if (webControl.GetType() == typeof(TextBox))
				{
					int effectiveMaxLength = Utility.GetEffectiveMaxLength(tableColumn);
					if (effectiveMaxLength > 0)
					{
						textBox2.MaxLength = effectiveMaxLength;
					}
				}
			}
			if (webControl != null && this.listReadOnlyColumns.Contains(text))
			{
				webControl.Enabled = false;
			}
			return webControl;
		}

		/// <summary>
		/// Binds the editor.
		/// </summary>
		/// <param name="tableSchema">The table schema.</param>
		/// <param name="keyId">The key id.</param>
		// Token: 0x06000871 RID: 2161 RVA: 0x000276C0 File Offset: 0x000258C0
		protected void BindEditor(TableSchema.Table tableSchema, string keyId)
		{
			SqlQuery sqlQuery = new Select(tableSchema.Provider).From(tableSchema).Where(tableSchema.PrimaryKey).IsEqualTo(keyId);
			using (IDataReader dataReader = sqlQuery.ExecuteReader())
			{
				if (dataReader.Read())
				{
					foreach (TableSchema.TableColumn tableColumn in tableSchema.Columns)
					{
						if (tableColumn.IsPrimaryKey)
						{
							Control control = this.FindControl("pkID" + tableColumn.ColumnName);
							if (control != null)
							{
								string text = dataReader[tableColumn.ColumnName].ToString();
								Type type = control.GetType();
								if (type == typeof(Label))
								{
									((Label)control).Text = text;
								}
								else if (type == typeof(DropDownList))
								{
									((DropDownList)control).SelectedValue = text;
								}
								else if (type == typeof(TextBox))
								{
									((TextBox)control).Text = text;
								}
							}
						}
						else
						{
							Control control2 = this.FindControl(tableColumn.ColumnName);
							if (control2 != null)
							{
								Type type2 = control2.GetType();
								if (type2 == typeof(TextBox))
								{
									TextBox textBox = (TextBox)control2;
									textBox.Text = dataReader[tableColumn.ColumnName].ToString();
								}
								else if (type2 == typeof(CheckBox))
								{
									if (!tableColumn.IsNullable || (tableColumn.IsNullable && dataReader[tableColumn.ColumnName] != DBNull.Value))
									{
										((CheckBox)control2).Checked = Convert.ToBoolean(dataReader[tableColumn.ColumnName]);
									}
								}
								else if (type2 == typeof(DropDownList))
								{
									((DropDownList)control2).SelectedValue = dataReader[tableColumn.ColumnName].ToString();
								}
								else if (type2 == typeof(CalendarControl))
								{
									DateTime dateTime;
									if (DateTime.TryParse(dataReader[tableColumn.ColumnName].ToString(), out dateTime))
									{
										CalendarControl calendarControl = (CalendarControl)control2;
										calendarControl.SelectedDate = new DateTime?(dateTime.Date);
									}
								}
								else if (type2 == typeof(Label))
								{
									((Label)control2).Text = dataReader[tableColumn.ColumnName].ToString();
								}
							}
						}
					}
				}
				dataReader.Close();
			}
		}

		/// <summary>
		/// Binds the grid.
		/// </summary>
		/// <param name="orderBy">The order by.</param>
		// Token: 0x06000872 RID: 2162 RVA: 0x00027970 File Offset: 0x00025B70
		protected void BindGrid(string orderBy)
		{
			if (this.TableSchema != null && this.TableSchema.PrimaryKey != null)
			{
				SqlQuery sqlQuery = new Select(this.TableSchema.Provider).From(this.TableSchema);
				if (!string.IsNullOrEmpty(this._whereExpression))
				{
					sqlQuery.WhereExpression(this._whereExpression);
				}
				if (this._whereCollection != null)
				{
					SqlQueryBridge.AddLegacyWhereCollection(sqlQuery, this._whereCollection);
				}
				string text = null;
				if (!string.IsNullOrEmpty(orderBy))
				{
					text = orderBy;
				}
				else if (this.ViewState["ORDER_BY"] != null)
				{
					text = (string)this.ViewState["ORDER_BY"];
				}
				int num = -1;
				if (!string.IsNullOrEmpty(text))
				{
					this.ViewState.Add("ORDER_BY", text);
					TableSchema.TableColumn tableColumn = this.TableSchema.GetColumn(text);
					if (tableColumn == null)
					{
						for (int i = 0; i < this.TableSchema.Columns.Count; i++)
						{
							TableSchema.TableColumn tableColumn2 = this.TableSchema.Columns[i];
							if (tableColumn2.IsForeignKey && !string.IsNullOrEmpty(tableColumn2.ForeignKeyTableName))
							{
								TableSchema.Table schema = DataService.GetSchema(tableColumn2.ForeignKeyTableName, this.ProviderName, TableType.Table);
								if (schema != null)
								{
									tableColumn = Utility.GetDisplayTableColumn(schema);
									num = i;
									break;
								}
							}
						}
					}
					if (tableColumn != null && tableColumn.MaxLength < 2048)
					{
						string text2 = (num > -1) ? ("J" + num) : tableColumn.ColumnName;
						if (this.ViewState["SORT_DIRECTION"] == null || (string)this.ViewState["SORT_DIRECTION"] == " ASC")
						{
							sqlQuery.OrderAsc(new string[]
							{
								text2
							});
							this.ViewState["SORT_DIRECTION"] = " ASC";
						}
						else
						{
							sqlQuery.OrderDesc(new string[]
							{
								text2
							});
							this.ViewState["SORT_DIRECTION"] = " DESC";
						}
					}
				}
				DataTable dataTable = sqlQuery.ExecuteJoinedDataSet().Tables[0];
				this.grid.DataSource = dataTable;
				this.grid.AutoGenerateColumns = false;
				this.grid.Columns.Clear();
				int num2 = 0;
				string columnName = this.TableSchema.PrimaryKey.ColumnName;
				if (Utility.IsMappingTable(this.TableSchema) && dataTable.Columns.Count > this.TableSchema.Columns.Count)
				{
					num2 = 1;
					columnName = dataTable.Columns[0].ColumnName;
				}
				this.grid.DataKeyNames = new string[]
				{
					columnName
				};
				CommandField commandField = new CommandField();
				commandField.ShowEditButton = true;
				commandField.EditText = "Edit";
				this.grid.Columns.Insert(0, commandField);
				for (int j = 0; j < this.TableSchema.Columns.Count; j++)
				{
					int index = j + num2;
					BoundField boundField = new BoundField();
					boundField.DataField = dataTable.Columns[index].ColumnName;
					boundField.SortExpression = dataTable.Columns[index].ColumnName;
					boundField.HtmlEncode = false;
					TableSchema.TableColumn tableColumn3 = this.TableSchema.Columns[j];
					if (tableColumn3.IsForeignKey)
					{
						TableSchema.Table table = (tableColumn3.ForeignKeyTableName == null) ? DataService.GetForeignKeyTable(tableColumn3, this.TableSchema) : DataService.GetSchema(tableColumn3.ForeignKeyTableName, this.ProviderName, TableType.Table);
						if (table != null)
						{
							boundField.HeaderText = table.DisplayName;
						}
					}
					else
					{
						boundField.HeaderText = tableColumn3.DisplayName;
					}
					if (!Utility.IsAuditField(dataTable.Columns[index].ColumnName) && !this.listHiddenGridColumns.Contains(dataTable.Columns[index].ColumnName.ToLower()))
					{
						this.grid.Columns.Add(boundField);
					}
				}
				this.grid.DataBind();
			}
		}

		/// <summary>
		/// Saves the editor.
		/// </summary>
		// Token: 0x06000873 RID: 2163 RVA: 0x00027D8B File Offset: 0x00025F8B
		private void SaveEditor()
		{
			if (this.Mode == Scaffold.ScaffoldMode.Edit)
			{
				this.UpdateRecord(this.PrimaryKeyControlValue);
			}
			else
			{
				this.InsertRecord();
			}
			this.SaveManyToMany();
			if (this.ReturnOnSave)
			{
				this.BuildWithModeChange(Scaffold.ScaffoldMode.List);
			}
		}

		/// <summary>
		/// Saves the many to many.
		/// </summary>
		// Token: 0x06000874 RID: 2164 RVA: 0x00027DC0 File Offset: 0x00025FC0
		private void SaveManyToMany()
		{
			foreach (TableSchema.ManyToManyRelationship manyToManyRelationship in this.ManyToManyCollection)
			{
				TableSchema.Table schema = DataService.GetSchema(manyToManyRelationship.MapTableName, this.ProviderName);
				CheckBoxList checkBoxList = (CheckBoxList)this.FindControl(schema.ClassName);
				if (checkBoxList != null)
				{
					ListItemCollection listItemCollection = new ListItemCollection();
					foreach (object obj in checkBoxList.Items)
					{
						ListItem listItem = (ListItem)obj;
						if (listItem.Selected)
						{
							listItemCollection.Add(listItem);
						}
					}
					SqlQuery sqlQuery = new Delete().From(schema).Where(manyToManyRelationship.MapTableLocalTableKeyColumn).IsEqualTo(this.PrimaryKeyControlValue);
					sqlQuery.Execute();
					foreach (object obj2 in listItemCollection)
					{
						ListItem listItem2 = (ListItem)obj2;
						Insert insert = new Insert(schema, false);
						insert.Value(schema.GetColumn(manyToManyRelationship.MapTableLocalTableKeyColumn), this.PrimaryKeyControlValue);
						insert.Value(schema.GetColumn(manyToManyRelationship.MapTableForeignTableKeyColumn), listItem2.Value);
						insert.Execute();
					}
				}
			}
		}

		/// <summary>
		/// Creates the editor.
		/// </summary>
		/// <param name="destination">The destination.</param>
		/// <param name="isEdit">if set to <c>true</c> [is edit].</param>
		// Token: 0x06000875 RID: 2165 RVA: 0x00027F78 File Offset: 0x00026178
		protected void CreateEditor(Control destination, bool isEdit)
		{
			HtmlTable htmlTable = new HtmlTable();
			if (Utility.IsMappingTable(this.TableSchema))
			{
				htmlTable = this.CreateManyMapper();
				destination.Controls.Add(htmlTable);
				return;
			}
			destination.Controls.Add(htmlTable);
			htmlTable.Width = "600px";
			if (this.ShowScaffoldCaption)
			{
				this.AddRow(htmlTable, string.Format("<h2>{0} Editor</h2>", this.TableSchema.DisplayName), 2);
			}
			foreach (TableSchema.TableColumn tableColumn in this.TableSchema.Columns)
			{
				Control editControl = this.GetEditControl(tableColumn);
				if (editControl != null)
				{
					string displayName = tableColumn.DisplayName;
					this.AddRow(htmlTable, displayName, editControl);
					if (this.listHiddenEditorColumns.Contains(tableColumn.ColumnName.ToLower()))
					{
						editControl.Parent.Parent.Visible = false;
					}
					if (editControl.GetType() == typeof(TextBox))
					{
						TextBox textBox = (TextBox)editControl;
						if (textBox.TextMode == TextBoxMode.MultiLine)
						{
							int effectiveMaxLength = Utility.GetEffectiveMaxLength(tableColumn);
							string arg = (effectiveMaxLength - textBox.Text.Length).ToString();
							string value = string.Format("return imposeMaxLength(event, this, {0}, {1});", effectiveMaxLength, htmlTable.Rows.Count);
							textBox.Attributes.Add("onkeyup", value);
							textBox.Attributes.Add("onChange", value);
							LiteralControl child = new LiteralControl(string.Format("<div style='padding: 2px;'><div style='float:left'>Characters Remaining:&nbsp;</div><div id=\"counter{0}\" style=\"visibility:hidden\">{1}</div></div>", htmlTable.Rows.Count, arg));
							textBox.Parent.Controls.Add(child);
						}
					}
				}
			}
			if (isEdit)
			{
				this.AddManyToMany(htmlTable);
			}
		}

		/// <summary>
		/// Special builder for many to many relational tables.
		/// </summary>
		/// <returns></returns>
		// Token: 0x06000876 RID: 2166 RVA: 0x0002815C File Offset: 0x0002635C
		private HtmlTable CreateManyMapper()
		{
			HtmlTable htmlTable = new HtmlTable();
			htmlTable.Width = "600px";
			if (this.ShowScaffoldCaption)
			{
				this.AddRow(htmlTable, string.Format("<h2>{0} Map</h2>", this.TableSchema.DisplayName), 2);
			}
			foreach (TableSchema.TableColumn tableColumn in this.TableSchema.Columns)
			{
				if (tableColumn.IsPrimaryKey)
				{
					string foreignKeyTableName = tableColumn.ForeignKeyTableName;
					SqlQuery sqlQuery = new Select(tableColumn.Table.Provider).From(foreignKeyTableName);
					DropDownList dropDownList = new DropDownList();
					dropDownList.ID = tableColumn.ColumnName;
					this.AddRow(htmlTable, foreignKeyTableName, dropDownList);
					using (IDataReader dataReader = sqlQuery.ExecuteReader())
					{
						while (dataReader.Read())
						{
							dropDownList.Items.Add(new ListItem(dataReader[1].ToString(), dataReader[0].ToString()));
						}
						dataReader.Close();
						continue;
					}
				}
				Control editControl = this.GetEditControl(tableColumn);
				this.AddRow(htmlTable, Utility.ParseCamelToProper(tableColumn.ColumnName), editControl);
			}
			return htmlTable;
		}

		/// <summary>
		/// Adds the many to many.
		/// </summary>
		/// <param name="htmlTable">The HTML table.</param>
		// Token: 0x06000877 RID: 2167 RVA: 0x000282B0 File Offset: 0x000264B0
		private void AddManyToMany(HtmlTable htmlTable)
		{
			foreach (TableSchema.ManyToManyRelationship manyToManyRelationship in this.ManyToManyCollection)
			{
				TableSchema.Table schema = DataService.GetSchema(manyToManyRelationship.MapTableName, this.ProviderName);
				TableSchema.Table schema2 = DataService.GetSchema(manyToManyRelationship.ForeignTableName, this.ProviderName);
				CheckBoxList checkBoxList = new CheckBoxList();
				checkBoxList.ID = schema.ClassName;
				this.AddRow(htmlTable, schema.DisplayName, checkBoxList);
				checkBoxList.Items.Clear();
				checkBoxList.RepeatColumns = 2;
				bool flag = Utility.GetEffectiveMaxLength(schema2.Columns[1]) < 256;
				SqlQuery sqlQuery = new Select(schema2.Provider).From(schema2);
				if (flag)
				{
					sqlQuery.OrderAsc(new string[]
					{
						schema2.Columns[1].ColumnName
					});
				}
				using (IDataReader dataReader = sqlQuery.ExecuteReader())
				{
					while (dataReader.Read())
					{
						checkBoxList.Items.Add(new ListItem(dataReader[1].ToString(), dataReader[0].ToString().ToLower()));
					}
					dataReader.Close();
				}
				List<string> list = new List<string>();
				SqlQuery sqlQuery2 = new Select(schema.Provider).From(schema).Where(schema.GetColumn(manyToManyRelationship.MapTableLocalTableKeyColumn)).IsEqualTo(this.PrimaryKeyValue);
				using (IDataReader dataReader2 = sqlQuery2.ExecuteReader())
				{
					while (dataReader2.Read())
					{
						list.Add(dataReader2[manyToManyRelationship.MapTableForeignTableKeyColumn].ToString().ToLower());
					}
					dataReader2.Close();
				}
				foreach (string value in list)
				{
					ListItem listItem = checkBoxList.Items.FindByValue(value);
					if (listItem != null)
					{
						listItem.Selected = true;
					}
				}
			}
		}

		// Token: 0x06000878 RID: 2168 RVA: 0x00028524 File Offset: 0x00026724
		private void BuildWithModeChange(Scaffold.ScaffoldMode mode)
		{
			this.Mode = mode;
			this.CreateChildControls();
		}

		/// <summary>
		/// Handles the Sorting event of the grid control.
		/// </summary>
		/// <param name="sender">The source of the event.</param>
		/// <param name="e">The <see cref="T:System.Web.UI.WebControls.GridViewSortEventArgs" /> instance containing the event data.</param>
		// Token: 0x06000879 RID: 2169 RVA: 0x00028534 File Offset: 0x00026734
		protected void grid_Sorting(object sender, GridViewSortEventArgs e)
		{
			string sortExpression = e.SortExpression;
			if (this.ViewState["SORT_DIRECTION"] == null || (string)this.ViewState["SORT_DIRECTION"] == " ASC")
			{
				this.ViewState["SORT_DIRECTION"] = " DESC";
			}
			else
			{
				this.ViewState["SORT_DIRECTION"] = " ASC";
			}
			this.Mode = Scaffold.ScaffoldMode.List;
			this.BindGrid(sortExpression);
		}

		/// <summary>
		/// Handles the Click event of the btnCancel control.
		/// </summary>
		/// <param name="sender">The source of the event.</param>
		/// <param name="e">The <see cref="T:System.EventArgs" /> instance containing the event data.</param>
		// Token: 0x0600087A RID: 2170 RVA: 0x000285B5 File Offset: 0x000267B5
		protected void btnCancel_Click(object sender, EventArgs e)
		{
			this.BuildWithModeChange(Scaffold.ScaffoldMode.List);
		}

		/// <summary>
		/// Handles the Click event of the btnSave control.
		/// </summary>
		/// <param name="sender">The source of the event.</param>
		/// <param name="e">The <see cref="T:System.EventArgs" /> instance containing the event data.</param>
		// Token: 0x0600087B RID: 2171 RVA: 0x000285C0 File Offset: 0x000267C0
		protected void btnSave_Click(object sender, EventArgs e)
		{
			try
			{
				this.SaveEditor();
				this.BuildWithModeChange(Scaffold.ScaffoldMode.List);
			}
			catch (DbException ex)
			{
				this.ShowMessage("<span style=\"color:#990000;font-weight:bold\">" + ex.Message + "</span>");
			}
		}

		/// <summary>
		/// Handles the Click event of the btnDelete control.
		/// </summary>
		/// <param name="sender">The source of the event.</param>
		/// <param name="e">The <see cref="T:System.EventArgs" /> instance containing the event data.</param>
		// Token: 0x0600087C RID: 2172 RVA: 0x0002860C File Offset: 0x0002680C
		protected void btnDelete_Click(object sender, EventArgs e)
		{
			this.DeleteRecord();
			this.BuildWithModeChange(Scaffold.ScaffoldMode.List);
		}

		/// <summary>
		/// Handles the Click event of the btnAdd control.
		/// </summary>
		/// <param name="sender">The source of the event.</param>
		/// <param name="e">The <see cref="T:System.EventArgs" /> instance containing the event data.</param>
		// Token: 0x0600087D RID: 2173 RVA: 0x0002861B File Offset: 0x0002681B
		protected void btnAdd_Click(object sender, EventArgs e)
		{
			this.BuildWithModeChange(Scaffold.ScaffoldMode.Add);
		}

		/// <summary>
		/// Handles the RowEditing event of the grid control.
		/// </summary>
		/// <param name="sender">The source of the event.</param>
		/// <param name="e">The <see cref="T:System.Web.UI.WebControls.GridViewEditEventArgs" /> instance containing the event data.</param>
		// Token: 0x0600087E RID: 2174 RVA: 0x00028624 File Offset: 0x00026824
		protected void grid_RowEditing(object sender, GridViewEditEventArgs e)
		{
			if (this.grid.DataKeys != null && this.grid.DataKeys.Count > e.NewEditIndex)
			{
				DataKey dataKey = this.grid.DataKeys[e.NewEditIndex];
				if (dataKey != null)
				{
					this.PrimaryKeyValue = dataKey.Value.ToString();
					this.BuildWithModeChange(Scaffold.ScaffoldMode.Edit);
				}
			}
		}

		// Token: 0x04000377 RID: 887
		private const string NO_PRIMARY_KEY = "The specified table does not contain a primary key, a requirement for use of the scaffolds, and much of SubSonic.";

		// Token: 0x04000378 RID: 888
		private const string NO_TABLE_NAME = "No <strong>TableName</strong> was specified. Please set this property, or set <strong>ScaffoldType</strong> to 'Auto'.";

		// Token: 0x04000379 RID: 889
		private const string NO_TABLE_SCHEMA = "No table was located with the <strong>TableName</strong> specified. Please change the property, or set <strong>ScaffoldType</strong> to 'Auto'.";

		// Token: 0x0400037A RID: 890
		protected const string ORDER_BY = "ORDER_BY";

		// Token: 0x0400037B RID: 891
		protected const string PK_ID = "pkID";

		// Token: 0x0400037C RID: 892
		protected const string PRIMARY_KEY_VALUE = "PRIMARY_KEY_VALUE";

		// Token: 0x0400037D RID: 893
		protected const string SCAFFOLD_MODE = "SCAFFOLD_MODE";

		// Token: 0x0400037E RID: 894
		protected const string SCAFFOLD_TYPE = "SCAFFOLD_TYPE";

		// Token: 0x0400037F RID: 895
		protected const string SORT_DIRECTION = "SORT_DIRECTION";

		// Token: 0x04000380 RID: 896
		protected readonly Button btnAdd = new Button();

		// Token: 0x04000381 RID: 897
		protected readonly Button btnCancel = new Button();

		// Token: 0x04000382 RID: 898
		protected readonly Button btnDelete = new Button();

		// Token: 0x04000383 RID: 899
		protected readonly Button btnSave = new Button();

		// Token: 0x04000384 RID: 900
		private readonly DropDownList ddlProviders = new DropDownList();

		// Token: 0x04000385 RID: 901
		private readonly DropDownList ddlTables = new DropDownList();

		// Token: 0x04000386 RID: 902
		protected readonly GridView grid = new GridView();

		// Token: 0x04000387 RID: 903
		protected readonly Label lblSorter = new Label();

		// Token: 0x04000388 RID: 904
		protected readonly List<string> listHiddenEditorColumns = new List<string>();

		// Token: 0x04000389 RID: 905
		protected readonly List<string> listHiddenGridColumns = new List<string>();

		// Token: 0x0400038A RID: 906
		protected readonly List<string> listReadOnlyColumns = new List<string>();

		// Token: 0x0400038B RID: 907
		protected readonly Panel surroundingPanel = new Panel();

		// Token: 0x0400038C RID: 908
		private bool _autoGenerateM2M = true;

		// Token: 0x0400038D RID: 909
		private string _buttonCssClass = "scaffoldButton";

		// Token: 0x0400038E RID: 910
		private string _checkBoxCssClass = "scaffoldCheckBox";

		// Token: 0x0400038F RID: 911
		private string _dropDownCssClass = "scaffoldDropDown";

		// Token: 0x04000390 RID: 912
		private string _editTableCssClass = "scaffoldEditTable";

		// Token: 0x04000391 RID: 913
		private string _editTableItemCaptionCellCssClass = "scaffoldEditItemCaption";

		// Token: 0x04000392 RID: 914
		private string _editTableItemCssClass = "scaffoldEditItem";

		// Token: 0x04000393 RID: 915
		private string _editTableLabelCssClass = "scaffoldEditTableLabel";

		// Token: 0x04000394 RID: 916
		private string _manyToManyMap;

		// Token: 0x04000395 RID: 917
		private string _providerName;

		// Token: 0x04000396 RID: 918
		private bool _returnOnSave;

		// Token: 0x04000397 RID: 919
		private bool _showScaffoldCaption = true;

		// Token: 0x04000398 RID: 920
		private string _textBoxCssClass = "scaffoldTextBox";

		// Token: 0x04000399 RID: 921
		private bool _useEmbeddedStyles;

		// Token: 0x0400039A RID: 922
		private List<Where> _whereCollection;

		// Token: 0x0400039B RID: 923
		private string _whereExpression = string.Empty;

		// Token: 0x0400039C RID: 924
		protected TableSchema.Table activeTableSchema;

		// Token: 0x0400039D RID: 925
		private string deleteConfirm = "Delete this record? This action cannot be undone...";

		// Token: 0x0400039E RID: 926
		private string tableName = string.Empty;

		// Token: 0x02000097 RID: 151
		public enum ScaffoldMode
		{
			// Token: 0x040003A0 RID: 928
			List,
			// Token: 0x040003A1 RID: 929
			Add,
			// Token: 0x040003A2 RID: 930
			Edit
		}

		// Token: 0x02000098 RID: 152
		public enum ScaffoldTypeEnum
		{
			// Token: 0x040003A4 RID: 932
			Normal,
			// Token: 0x040003A5 RID: 933
			Auto
		}
	}
}
