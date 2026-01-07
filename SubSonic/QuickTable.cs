using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Text;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using SubSonic.Sugar;
using SubSonic.Utilities;

namespace SubSonic
{
	/// <summary>
	/// Summary for the QuickTable class
	/// </summary>
	// Token: 0x02000047 RID: 71
	[DefaultProperty("TableName")]
	[ToolboxData("<{0}:QuickTable runat=server></{0}:QuickTable>")]
	public class QuickTable : WebControl, INamingContainer
	{
		/// <summary>
		/// Gets or sets a value indicating whether [show sort].
		/// </summary>
		/// <value><c>true</c> if [show sort]; otherwise, <c>false</c>.</value>
		// Token: 0x170000B4 RID: 180
		// (get) Token: 0x0600036A RID: 874 RVA: 0x0000E8A0 File Offset: 0x0000CAA0
		// (set) Token: 0x0600036B RID: 875 RVA: 0x0000E8A8 File Offset: 0x0000CAA8
		public bool ShowSort
		{
			get
			{
				return this.showSort;
			}
			set
			{
				this.showSort = value;
			}
		}

		/// <summary>
		/// Gets or sets the column list.
		/// </summary>
		/// <value>The column list.</value>
		// Token: 0x170000B5 RID: 181
		// (get) Token: 0x0600036C RID: 876 RVA: 0x0000E8B1 File Offset: 0x0000CAB1
		// (set) Token: 0x0600036D RID: 877 RVA: 0x0000E8B9 File Offset: 0x0000CAB9
		public string ColumnList
		{
			get
			{
				return this.columnList;
			}
			set
			{
				this.columnList = value;
			}
		}

		/// <summary>
		/// Gets or sets the name of the provider.
		/// </summary>
		/// <value>The name of the provider.</value>
		// Token: 0x170000B6 RID: 182
		// (get) Token: 0x0600036E RID: 878 RVA: 0x0000E8C2 File Offset: 0x0000CAC2
		// (set) Token: 0x0600036F RID: 879 RVA: 0x0000E8E7 File Offset: 0x0000CAE7
		public string ProviderName
		{
			get
			{
				if (string.IsNullOrEmpty(this.providerName))
				{
					this.providerName = DataService.Provider.Name;
				}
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
		// Token: 0x170000B7 RID: 183
		// (get) Token: 0x06000370 RID: 880 RVA: 0x0000E8F0 File Offset: 0x0000CAF0
		// (set) Token: 0x06000371 RID: 881 RVA: 0x0000E8F8 File Offset: 0x0000CAF8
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
		/// Gets or sets the size of the page.
		/// </summary>
		/// <value>The size of the page.</value>
		// Token: 0x170000B8 RID: 184
		// (get) Token: 0x06000372 RID: 882 RVA: 0x0000E901 File Offset: 0x0000CB01
		// (set) Token: 0x06000373 RID: 883 RVA: 0x0000E909 File Offset: 0x0000CB09
		public int PageSize
		{
			get
			{
				return this.pageSize;
			}
			set
			{
				this.pageSize = value;
			}
		}

		/// <summary>
		/// Gets or sets the index of the page.
		/// </summary>
		/// <value>The index of the page.</value>
		// Token: 0x170000B9 RID: 185
		// (get) Token: 0x06000374 RID: 884 RVA: 0x0000E912 File Offset: 0x0000CB12
		// (set) Token: 0x06000375 RID: 885 RVA: 0x0000E91A File Offset: 0x0000CB1A
		public int PageIndex
		{
			get
			{
				return this.pageIndex;
			}
			set
			{
				this.pageIndex = value;
			}
		}

		/// <summary>
		/// Gets or sets the link to page.
		/// </summary>
		/// <value>The link to page.</value>
		// Token: 0x170000BA RID: 186
		// (get) Token: 0x06000376 RID: 886 RVA: 0x0000E923 File Offset: 0x0000CB23
		// (set) Token: 0x06000377 RID: 887 RVA: 0x0000E92B File Offset: 0x0000CB2B
		public string LinkToPage
		{
			get
			{
				return this.linkToPage;
			}
			set
			{
				this.linkToPage = value;
			}
		}

		/// <summary>
		/// Gets or sets the link on column.
		/// </summary>
		/// <value>The link on column.</value>
		// Token: 0x170000BB RID: 187
		// (get) Token: 0x06000378 RID: 888 RVA: 0x0000E934 File Offset: 0x0000CB34
		// (set) Token: 0x06000379 RID: 889 RVA: 0x0000E93C File Offset: 0x0000CB3C
		public string LinkOnColumn
		{
			get
			{
				return this.linkOnColumn;
			}
			set
			{
				this.linkOnColumn = value;
			}
		}

		/// <summary>
		/// Gets or sets the where collection.
		/// </summary>
		/// <value>The where collection.</value>
		// Token: 0x170000BC RID: 188
		// (get) Token: 0x0600037A RID: 890 RVA: 0x0000E945 File Offset: 0x0000CB45
		// (set) Token: 0x0600037B RID: 891 RVA: 0x0000E94D File Offset: 0x0000CB4D
		public List<Where> WhereCollection
		{
			get
			{
				return this.whereCollection;
			}
			set
			{
				this.whereCollection = value;
			}
		}

		/// <summary>
		/// Gets or sets the where expression.
		/// </summary>
		/// <value>The where expression.</value>
		// Token: 0x170000BD RID: 189
		// (get) Token: 0x0600037C RID: 892 RVA: 0x0000E956 File Offset: 0x0000CB56
		// (set) Token: 0x0600037D RID: 893 RVA: 0x0000E95E File Offset: 0x0000CB5E
		public string WhereExpression
		{
			get
			{
				return this.whereExpression;
			}
			set
			{
				this.whereExpression = value;
			}
		}

		/// <summary>
		/// Gets or sets the header link CSS class.
		/// </summary>
		/// <value>The header link CSS class.</value>
		// Token: 0x170000BE RID: 190
		// (get) Token: 0x0600037E RID: 894 RVA: 0x0000E967 File Offset: 0x0000CB67
		// (set) Token: 0x0600037F RID: 895 RVA: 0x0000E96F File Offset: 0x0000CB6F
		public string HeaderLinkCSSClass
		{
			get
			{
				return this.headerLinkCSSClass;
			}
			set
			{
				this.headerLinkCSSClass = value;
			}
		}

		/// <summary>
		/// Gets or sets the table CSS class.
		/// </summary>
		/// <value>The table CSS class.</value>
		// Token: 0x170000BF RID: 191
		// (get) Token: 0x06000380 RID: 896 RVA: 0x0000E978 File Offset: 0x0000CB78
		// (set) Token: 0x06000381 RID: 897 RVA: 0x0000E980 File Offset: 0x0000CB80
		public string TableCSSClass
		{
			get
			{
				return this.tableCSSClass;
			}
			set
			{
				this.tableCSSClass = value;
			}
		}

		/// <summary>
		/// Gets or sets the table header CSS class.
		/// </summary>
		/// <value>The table header CSS class.</value>
		// Token: 0x170000C0 RID: 192
		// (get) Token: 0x06000382 RID: 898 RVA: 0x0000E989 File Offset: 0x0000CB89
		// (set) Token: 0x06000383 RID: 899 RVA: 0x0000E991 File Offset: 0x0000CB91
		public string TableHeaderCSSClass
		{
			get
			{
				return this.tableHeaderCSSClass;
			}
			set
			{
				this.tableHeaderCSSClass = value;
			}
		}

		/// <summary>
		/// Gets or sets the table cell CSS class.
		/// </summary>
		/// <value>The table cell CSS class.</value>
		// Token: 0x170000C1 RID: 193
		// (get) Token: 0x06000384 RID: 900 RVA: 0x0000E99A File Offset: 0x0000CB9A
		// (set) Token: 0x06000385 RID: 901 RVA: 0x0000E9A2 File Offset: 0x0000CBA2
		public string TableCellCSSClass
		{
			get
			{
				return this.tableCellCSSClass;
			}
			set
			{
				this.tableCellCSSClass = value;
			}
		}

		/// <summary>
		/// Gets or sets the table alternating CSS class.
		/// </summary>
		/// <value>The table alternating CSS class.</value>
		// Token: 0x170000C2 RID: 194
		// (get) Token: 0x06000386 RID: 902 RVA: 0x0000E9AB File Offset: 0x0000CBAB
		// (set) Token: 0x06000387 RID: 903 RVA: 0x0000E9B3 File Offset: 0x0000CBB3
		public string TableAlternatingCSSClass
		{
			get
			{
				return this.tableAlternatingCSSClass;
			}
			set
			{
				this.tableAlternatingCSSClass = value;
			}
		}

		/// <summary>
		/// Gets or sets the pager CSS.
		/// </summary>
		/// <value>The pager CSS.</value>
		// Token: 0x170000C3 RID: 195
		// (get) Token: 0x06000388 RID: 904 RVA: 0x0000E9BC File Offset: 0x0000CBBC
		// (set) Token: 0x06000389 RID: 905 RVA: 0x0000E9C4 File Offset: 0x0000CBC4
		public string PagerCSS
		{
			get
			{
				return this.pagerCSS;
			}
			set
			{
				this.pagerCSS = value;
			}
		}

		/// <summary>
		/// Gets or sets the page button CSS class.
		/// </summary>
		/// <value>The page button CSS class.</value>
		// Token: 0x170000C4 RID: 196
		// (get) Token: 0x0600038A RID: 906 RVA: 0x0000E9CD File Offset: 0x0000CBCD
		// (set) Token: 0x0600038B RID: 907 RVA: 0x0000E9D5 File Offset: 0x0000CBD5
		public string PageButtonCSSClass
		{
			get
			{
				return this.pagerButtonCSS;
			}
			set
			{
				this.pagerButtonCSS = value;
			}
		}

		/// <summary>
		/// Gets or sets the total records.
		/// </summary>
		/// <value>The total records.</value>
		// Token: 0x170000C5 RID: 197
		// (get) Token: 0x0600038C RID: 908 RVA: 0x0000E9DE File Offset: 0x0000CBDE
		// (set) Token: 0x0600038D RID: 909 RVA: 0x0000E9E6 File Offset: 0x0000CBE6
		public int TotalRecords
		{
			get
			{
				return this.totalRecords;
			}
			set
			{
				this.totalRecords = value;
			}
		}

		/// <summary>
		/// Gets or sets the total pages.
		/// </summary>
		/// <value>The total pages.</value>
		// Token: 0x170000C6 RID: 198
		// (get) Token: 0x0600038E RID: 910 RVA: 0x0000E9EF File Offset: 0x0000CBEF
		// (set) Token: 0x0600038F RID: 911 RVA: 0x0000E9F7 File Offset: 0x0000CBF7
		public int TotalPages
		{
			get
			{
				return this.totalPages;
			}
			set
			{
				this.totalPages = value;
			}
		}

		/// <summary>
		/// Gets or sets the button first text.
		/// </summary>
		/// <value>The button first text.</value>
		// Token: 0x170000C7 RID: 199
		// (get) Token: 0x06000390 RID: 912 RVA: 0x0000EA00 File Offset: 0x0000CC00
		// (set) Token: 0x06000391 RID: 913 RVA: 0x0000EA08 File Offset: 0x0000CC08
		public string ButtonFirstText
		{
			get
			{
				return this.buttonFirstText;
			}
			set
			{
				this.buttonFirstText = value;
			}
		}

		/// <summary>
		/// Gets or sets the button previous text.
		/// </summary>
		/// <value>The button previous text.</value>
		// Token: 0x170000C8 RID: 200
		// (get) Token: 0x06000392 RID: 914 RVA: 0x0000EA11 File Offset: 0x0000CC11
		// (set) Token: 0x06000393 RID: 915 RVA: 0x0000EA19 File Offset: 0x0000CC19
		public string ButtonPreviousText
		{
			get
			{
				return this.buttonPreviousText;
			}
			set
			{
				this.buttonPreviousText = value;
			}
		}

		/// <summary>
		/// Gets or sets the button next text.
		/// </summary>
		/// <value>The button next text.</value>
		// Token: 0x170000C9 RID: 201
		// (get) Token: 0x06000394 RID: 916 RVA: 0x0000EA22 File Offset: 0x0000CC22
		// (set) Token: 0x06000395 RID: 917 RVA: 0x0000EA2A File Offset: 0x0000CC2A
		public string ButtonNextText
		{
			get
			{
				return this.buttonNextText;
			}
			set
			{
				this.buttonNextText = value;
			}
		}

		/// <summary>
		/// Gets or sets the button last text.
		/// </summary>
		/// <value>The button last text.</value>
		// Token: 0x170000CA RID: 202
		// (get) Token: 0x06000396 RID: 918 RVA: 0x0000EA33 File Offset: 0x0000CC33
		// (set) Token: 0x06000397 RID: 919 RVA: 0x0000EA3B File Offset: 0x0000CC3B
		public string ButtonLastText
		{
			get
			{
				return this.buttonLastText;
			}
			set
			{
				this.buttonLastText = value;
			}
		}

		/// <summary>
		/// Gets or sets the sort by.
		/// </summary>
		/// <value>The sort by.</value>
		// Token: 0x170000CB RID: 203
		// (get) Token: 0x06000398 RID: 920 RVA: 0x0000EA44 File Offset: 0x0000CC44
		// (set) Token: 0x06000399 RID: 921 RVA: 0x0000EA4C File Offset: 0x0000CC4C
		public string SortBy
		{
			get
			{
				return this.sortBy;
			}
			set
			{
				this.sortBy = value;
			}
		}

		/// <summary>
		/// Gets or sets the sort direction.
		/// </summary>
		/// <value>The sort direction.</value>
		// Token: 0x170000CC RID: 204
		// (get) Token: 0x0600039A RID: 922 RVA: 0x0000EA55 File Offset: 0x0000CC55
		// (set) Token: 0x0600039B RID: 923 RVA: 0x0000EA5D File Offset: 0x0000CC5D
		public string SortDirection
		{
			get
			{
				return this.sortDirection;
			}
			set
			{
				this.sortDirection = value;
			}
		}

		/// <summary>
		/// Adds the header text.
		/// </summary>
		/// <param name="tableColumn">The table column.</param>
		/// <param name="tdHeaderCell">The td header cell.</param>
		/// <param name="overrideText">The override text.</param>
		// Token: 0x0600039C RID: 924 RVA: 0x0000EA68 File Offset: 0x0000CC68
		private void AddHeaderText(TableSchema.TableColumn tableColumn, HtmlTableCell tdHeaderCell, string overrideText)
		{
			if (this.showSort)
			{
				LinkButton linkButton = new LinkButton();
				linkButton.ID = "btn" + tableColumn.ColumnName;
				linkButton.CommandArgument = tableColumn.ColumnName;
				linkButton.Text = (string.IsNullOrEmpty(overrideText) ? tableColumn.DisplayName : overrideText);
				if (!string.IsNullOrEmpty(this.headerLinkCSSClass))
				{
					linkButton.CssClass = this.headerLinkCSSClass;
				}
				else
				{
					linkButton.Attributes.Add("style", "text-decoration:none;color:black;font-size:12pt;font-family:arial;");
				}
				tdHeaderCell.Controls.Add(linkButton);
				if (tableColumn.IsNumeric)
				{
					tdHeaderCell.Align = "right";
				}
				else if (tableColumn.IsDateTime)
				{
					tdHeaderCell.Align = "center";
				}
				linkButton.Click += this.Sort_Click;
				return;
			}
			tdHeaderCell.InnerHtml = (string.IsNullOrEmpty(overrideText) ? overrideText : tableColumn.DisplayName);
		}

		/// <summary>
		/// Ensures the totals.
		/// </summary>
		/// <param name="qry">The qry.</param>
		// Token: 0x0600039D RID: 925 RVA: 0x0000EB50 File Offset: 0x0000CD50
		private void EnsureTotals(SqlQuery qry)
		{
			if (this.pageSize > 0)
			{
				if (this.ViewState["totalRecords"] == null)
				{
					int num = qry.PageSize;
					qry.PageSize = 0;
					this.TotalRecords = qry.GetRecordCount();
					qry.PageSize = num;
					this.ViewState["totalRecords"] = this.TotalRecords;
				}
				else
				{
					this.TotalRecords = (int)this.ViewState["totalRecords"];
				}
				this.totalPages = ((this.totalRecords % this.pageSize == 0) ? (this.totalRecords / this.pageSize) : (this.totalRecords / this.pageSize + 1));
				this.lblRecordCount.Text = string.Concat(new object[]
				{
					" of ",
					this.totalPages,
					" (",
					this.totalRecords,
					" total) "
				});
				if (this.ddlPages.Items.Count == 0)
				{
					for (int i = 1; i <= this.totalPages; i++)
					{
						this.ddlPages.Items.Add(new ListItem(i.ToString(), i.ToString()));
					}
				}
			}
		}

		/// <summary>
		/// Loads the grid.
		/// </summary>
		// Token: 0x0600039E RID: 926 RVA: 0x0000EC9C File Offset: 0x0000CE9C
		private void LoadGrid()
		{
			if (string.IsNullOrEmpty(this.tableName))
			{
				throw new ArgumentException("No tableName property set - please be sure to set the name of the table or view you'd like to see", this.tableName);
			}
			this.DecideSortDirection();
			DataProvider instance = DataService.GetInstance(this.ProviderName);
			SqlQuery sqlQuery = new Select(instance).From(this.tableName);
			StringBuilder stringBuilder = new StringBuilder("*");
			if (!string.IsNullOrEmpty(this.columnList))
			{
				stringBuilder = new StringBuilder();
				for (int i = 0; i < this.colList.Count; i++)
				{
					stringBuilder.Append(this.colList[i].ToString().Trim());
					if (i + 1 < this.colList.Count)
					{
						stringBuilder.Append(",");
					}
				}
			}
			sqlQuery.SelectColumnList = stringBuilder.ToString().Split(new char[]
			{
				','
			}, StringSplitOptions.RemoveEmptyEntries);
			if (!string.IsNullOrEmpty(this.sortBy))
			{
				TableSchema.TableColumn column = instance.GetTableSchema(this.tableName, TableType.Table).GetColumn(this.sortBy);
				if (column != null && column.MaxLength < 2048 && column.DataType != DbType.Binary && column.DataType != DbType.Byte)
				{
					if (string.IsNullOrEmpty(this.sortDirection) || this.sortDirection.Trim() == " ASC".Trim())
					{
						sqlQuery.OrderAsc(new string[]
						{
							this.sortBy
						});
					}
					else
					{
						sqlQuery.OrderDesc(new string[]
						{
							this.sortBy
						});
					}
				}
			}
			if (this.pageSize > 0)
			{
				sqlQuery.Paged(this.pageIndex, this.pageSize);
				this.ddlPages.SelectedValue = this.pageIndex.ToString();
			}
			sqlQuery.CheckLogicalDelete();
			if (!string.IsNullOrEmpty(this.whereExpression))
			{
				sqlQuery.WhereExpression(this.whereExpression);
			}
			SqlQueryBridge.AddLegacyWhereCollection(sqlQuery, this.whereCollection);
			DataSet dataSet = sqlQuery.ExecuteDataSet();
			if (dataSet.Tables.Count > 0)
			{
				this.dataSource = dataSet.Tables[0];
				this.EnsureTotals(sqlQuery);
				this.SetPagingButtonState();
				this.BuildRows();
				return;
			}
			throw new Exception("Bad query - no data returned. Did you set the correct provider?");
		}

		/// <summary>
		/// Called by the ASP.NET page framework to notify server controls that use composition-based implementation to create any child controls they contain in preparation for posting back or rendering.
		/// </summary>
		// Token: 0x0600039F RID: 927 RVA: 0x0000EED8 File Offset: 0x0000D0D8
		protected override void CreateChildControls()
		{
			base.CreateChildControls();
			this.tbl.CellPadding = 3;
			this.tbl.CellSpacing = 0;
			this.tbl.Width = "100%";
			this.tblPage.Width = "100%";
			this.trTop.Cells.Add(this.tdTop);
			this.tblWrap.Rows.Add(this.trTop);
			this.trBottom.Cells.Add(this.tdBottom);
			this.tblWrap.Rows.Add(this.trBottom);
			this.tdTop.Controls.Add(this.tbl);
			this.tdBottom.Controls.Add(this.tblPage);
			this.Controls.Add(this.tblWrap);
			if (!string.IsNullOrEmpty(this.tableCSSClass))
			{
				this.tbl.Attributes.Add("class", this.tableCSSClass);
			}
			else
			{
				this.tbl.Attributes.Add("style", this.tableStyle);
			}
			if (!string.IsNullOrEmpty(this.pagerButtonCSS))
			{
				this.btnFirst.Attributes.Add("class", this.pagerButtonCSS);
				this.btnPrev.Attributes.Add("class", this.pagerButtonCSS);
				this.btnNext.Attributes.Add("class", this.pagerButtonCSS);
				this.btnLast.Attributes.Add("class", this.pagerButtonCSS);
				this.ddlPages.Attributes.Add("class", this.pagerButtonCSS);
			}
			else
			{
				this.btnFirst.Attributes.Add("style", "border:1px solid #cccccc;background-color:whitesmoke;font-family:helvetica;font-size:10pt");
				this.btnPrev.Attributes.Add("style", "border:1px solid #cccccc;background-color:whitesmoke;font-family:helvetica;font-size:10pt");
				this.btnNext.Attributes.Add("style", "border:1px solid #cccccc;background-color:whitesmoke;font-family:helvetica;font-size:10pt");
				this.btnLast.Attributes.Add("style", "border:1px solid #cccccc;background-color:whitesmoke;font-family:helvetica;font-size:10pt");
				this.ddlPages.Attributes.Add("style", "border:1px solid #cccccc;background-color:whitesmoke;font-family:helvetica;font-size:10pt");
			}
			this.schema = DataService.GetSchema(this.tableName, this.ProviderName, TableType.Table);
			if (this.schema == null)
			{
				this.schema = DataService.GetSchema(this.tableName, this.ProviderName, TableType.View);
			}
			if (this.schema == null)
			{
				throw new Exception("Can't find a table names " + this.tableName + ". Did you set the correct providerName?");
			}
			this.BuildHeader();
			this.BuildPager();
			this.LoadGrid();
			this.trBottom.Visible = (this.pageSize < this.totalRecords);
		}

		/// <summary>
		/// Handles the Click event of the Sort control.
		/// </summary>
		/// <param name="sender">The source of the event.</param>
		/// <param name="e">The <see cref="T:System.EventArgs" /> instance containing the event data.</param>
		// Token: 0x060003A0 RID: 928 RVA: 0x0000F1A4 File Offset: 0x0000D3A4
		private void Sort_Click(object sender, EventArgs e)
		{
			LinkButton linkButton = (LinkButton)sender;
			this.SortBy = linkButton.CommandArgument;
			this.LoadGrid();
		}

		/// <summary>
		/// Decides the sort direction.
		/// </summary>
		// Token: 0x060003A1 RID: 929 RVA: 0x0000F1CC File Offset: 0x0000D3CC
		private void DecideSortDirection()
		{
			if (this.ViewState["sortBy"] == null)
			{
				this.ViewState["sortBy"] = this.SortBy;
				return;
			}
			string a = this.ViewState["sortBy"].ToString();
			if (string.IsNullOrEmpty(this.SortBy))
			{
				this.SortBy = a;
				return;
			}
			if (a == this.SortBy)
			{
				this.SortDirection = " DESC";
				this.ViewState["sortBy"] = null;
				return;
			}
			this.ViewState["sortBy"] = this.SortBy;
		}

		/// <summary>
		/// Builds the header.
		/// </summary>
		// Token: 0x060003A2 RID: 930 RVA: 0x0000F270 File Offset: 0x0000D470
		private void BuildHeader()
		{
			this.tr = new HtmlTableRow();
			string[] array = this.columnList.Split(new char[]
			{
				','
			}, StringSplitOptions.RemoveEmptyEntries);
			if (array.Length != 0)
			{
				string[] array2 = array;
				int i = 0;
				while (i < array2.Length)
				{
					string text = array2[i];
					this.td = new HtmlTableCell();
					if (!string.IsNullOrEmpty(this.tableHeaderCSSClass))
					{
						this.td.Attributes.Add("class", this.tableHeaderCSSClass);
					}
					else
					{
						this.td.Attributes.Add("style", "font-weight:bold; text-align:center;font-family:arial;font-size:12pt;border-bottom:1px solid #666666;");
					}
					if (text.Contains(":"))
					{
						string[] array3 = text.Split(new char[]
						{
							':'
						}, StringSplitOptions.RemoveEmptyEntries);
						try
						{
							TableSchema.TableColumn tableColumn = this.schema.GetColumn(array3[0].Trim()) ?? this.schema.GetColumn(array3[1].Trim());
							if (tableColumn == null)
							{
								throw new Exception("Can't find a column for this table named " + array3[0] + " or " + array3[1]);
							}
							this.colList.Add(tableColumn.ColumnName.ToLower());
							this.AddHeaderText(tableColumn, this.td, array3[1]);
							goto IL_189;
						}
						catch
						{
							throw new Exception("Invalid Custom Columns. If you want to pass in a custom colum, it should be in the form 'columnName:Replacement Name'");
						}
						goto IL_136;
					}
					goto IL_136;
					IL_189:
					this.tr.Cells.Add(this.td);
					i++;
					continue;
					IL_136:
					TableSchema.TableColumn column = this.schema.GetColumn(text.Trim());
					if (column == null)
					{
						throw new Exception("Can't find a column for this table named " + text);
					}
					this.colList.Add(column.ColumnName.ToLower());
					this.AddHeaderText(column, this.td, string.Empty);
					goto IL_189;
				}
			}
			else
			{
				foreach (TableSchema.TableColumn tableColumn2 in this.schema.Columns)
				{
					this.td = new HtmlTableCell();
					this.td.Attributes.Add("style", "font-weight:bold; text-align:center;font-family:arial;font-size:12pt;border-bottom:1px solid #666666;");
					this.AddHeaderText(tableColumn2, this.td, string.Empty);
					this.tr.Cells.Add(this.td);
					this.colList.Add(tableColumn2.ColumnName.ToLower());
				}
			}
			this.tbl.Rows.Add(this.tr);
		}

		/// <summary>
		/// Builds the rows.
		/// </summary>
		// Token: 0x060003A3 RID: 931 RVA: 0x0000F500 File Offset: 0x0000D700
		private void BuildRows()
		{
			for (int i = this.tbl.Rows.Count - 1; i > 0; i--)
			{
				this.tbl.Rows.RemoveAt(i);
			}
			string key = string.IsNullOrEmpty(this.tableCellCSSClass) ? "style" : "class";
			string value = string.IsNullOrEmpty(this.tableCellCSSClass) ? "padding:3px;background-color:white;font-family:arial;font-size:10pt;" : this.tableCellCSSClass;
			string value2 = string.IsNullOrEmpty(this.tableCellCSSClass) ? "padding:3px;background-color:whitesmoke;font-family:arial;font-size:10pt;" : this.tableAlternatingCSSClass;
			int count = this.dataSource.Rows.Count;
			for (int j = 0; j < count; j++)
			{
				DataRow dataRow = this.dataSource.Rows[j];
				this.tr = new HtmlTableRow();
				if (Numbers.IsEven(j))
				{
					this.tr.Attributes.Add(key, value);
				}
				else
				{
					this.tr.Attributes.Add(key, value2);
				}
				int num = 0;
				for (int k = 0; k < this.colList.Count; k++)
				{
					string text = this.colList[k].ToString();
					TableSchema.TableColumn column = this.schema.GetColumn(text);
					this.td = new HtmlTableCell();
					if (column.IsDateTime)
					{
						DateTime dateTime;
						if (DateTime.TryParse(dataRow[text].ToString(), out dateTime))
						{
							this.td.InnerHtml = dateTime.ToShortDateString();
						}
						else
						{
							this.td.InnerHtml = dataRow[text].ToString();
						}
						this.td.Align = "center";
					}
					else if (column.DataType == DbType.Currency)
					{
						decimal num2;
						decimal.TryParse(dataRow[text].ToString(), out num2);
						this.td.InnerHtml = num2.ToString("c");
						this.td.Align = "right";
					}
					else if (column.IsNumeric)
					{
						this.td.InnerHtml = dataRow[text].ToString();
						this.td.Align = "right";
					}
					else
					{
						this.td.InnerHtml = dataRow[text].ToString();
					}
					if (!string.IsNullOrEmpty(this.linkToPage))
					{
						string innerHtml;
						if (this.schema.PrimaryKey != null && this.linkToPage.Contains("{0}"))
						{
							innerHtml = string.Concat(new string[]
							{
								"<a href=\"",
								this.linkToPage.Replace("{0}", dataRow[this.schema.PrimaryKey.ColumnName].ToString()),
								"\">",
								this.td.InnerHtml,
								"</a>"
							});
						}
						else if (this.schema.PrimaryKey != null)
						{
							innerHtml = string.Concat(new object[]
							{
								"<a href=\"",
								this.linkToPage,
								"?id=",
								dataRow[this.schema.PrimaryKey.ColumnName],
								"\">",
								this.td.InnerHtml,
								"</a>"
							});
						}
						else if (!string.IsNullOrEmpty(this.linkOnColumn) && this.linkToPage.Contains("{0}"))
						{
							innerHtml = string.Concat(new string[]
							{
								"<a href=\"",
								this.linkToPage.Replace("{0}", dataRow[this.linkOnColumn].ToString()),
								"\">",
								this.td.InnerHtml,
								"</a>"
							});
						}
						else if (!string.IsNullOrEmpty(this.linkOnColumn))
						{
							innerHtml = string.Concat(new object[]
							{
								"<a href=\"",
								this.linkToPage,
								"?id=",
								dataRow[this.linkOnColumn],
								"\">",
								this.td.InnerHtml,
								"</a>"
							});
						}
						else
						{
							innerHtml = string.Concat(new string[]
							{
								"<a href=\"",
								this.linkToPage,
								"\">",
								this.td.InnerHtml,
								"</a>"
							});
						}
						if ((!string.IsNullOrEmpty(this.linkOnColumn) && Utility.IsMatch(this.linkOnColumn, text)) || num == 0)
						{
							this.td.InnerHtml = innerHtml;
						}
					}
					this.tr.Cells.Add(this.td);
					num++;
				}
				this.tbl.Rows.Add(this.tr);
			}
		}

		/// <summary>
		/// Builds the pager.
		/// </summary>
		// Token: 0x060003A4 RID: 932 RVA: 0x0000FA00 File Offset: 0x0000DC00
		private void BuildPager()
		{
			if (this.pageSize > 0)
			{
				HtmlTableRow htmlTableRow = new HtmlTableRow();
				this.tblPage.Rows.Add(htmlTableRow);
				HtmlTableCell htmlTableCell = new HtmlTableCell();
				htmlTableRow.Cells.Add(htmlTableCell);
				this.litPagerLabel.Text = " Page ";
				htmlTableCell.Controls.Add(this.btnFirst);
				htmlTableCell.Controls.Add(this.btnPrev);
				htmlTableCell.Controls.Add(this.litPagerLabel);
				htmlTableCell.Controls.Add(this.ddlPages);
				htmlTableCell.Controls.Add(this.lblRecordCount);
				htmlTableCell.Controls.Add(this.btnNext);
				htmlTableCell.Controls.Add(this.btnLast);
				this.btnFirst.Text = this.buttonFirstText;
				this.btnLast.Text = this.buttonLastText;
				this.btnPrev.Text = this.buttonPreviousText;
				this.btnNext.Text = this.buttonNextText;
				this.btnFirst.CommandArgument = "1";
				this.btnFirst.Click += this.Paging_Click;
				this.btnLast.Click += this.Paging_Click;
				this.btnPrev.Click += this.Paging_Click;
				this.btnNext.Click += this.Paging_Click;
				this.ddlPages.SelectedIndexChanged += this.ddlPages_SelectedIndexChanged;
				this.ddlPages.AutoPostBack = true;
				htmlTableCell.ColSpan = this.colList.Count;
				htmlTableCell.Align = "center";
				if (!string.IsNullOrEmpty(this.pagerCSS))
				{
					htmlTableCell.Attributes.Add("class", this.pagerCSS);
				}
				else
				{
					htmlTableCell.Attributes.Add("style", "alignment:center; font-size:10pt;font-family:arial;border-top:1px solid #666666;margin-top:5px");
				}
				this.tblPage.Rows.Add(htmlTableRow);
			}
		}

		/// <summary>
		/// Handles the SelectedIndexChanged event of the ddlPages control.
		/// </summary>
		/// <param name="sender">The source of the event.</param>
		/// <param name="e">The <see cref="T:System.EventArgs" /> instance containing the event data.</param>
		// Token: 0x060003A5 RID: 933 RVA: 0x0000FC03 File Offset: 0x0000DE03
		private void ddlPages_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.pageIndex = int.Parse(this.ddlPages.SelectedValue);
			this.ViewState["currentPage"] = this.pageIndex;
			this.LoadGrid();
		}

		/// <summary>
		/// Handles the Click event of the Paging control.
		/// </summary>
		/// <param name="sender">The source of the event.</param>
		/// <param name="e">The <see cref="T:System.EventArgs" /> instance containing the event data.</param>
		// Token: 0x060003A6 RID: 934 RVA: 0x0000FC3C File Offset: 0x0000DE3C
		private void Paging_Click(object sender, EventArgs e)
		{
			Button button = (Button)sender;
			int num;
			int.TryParse(button.CommandArgument, out num);
			this.PageIndex = num;
			this.ViewState["currentPage"] = num;
			this.LoadGrid();
		}

		/// <summary>
		/// Sets the state of the paging button.
		/// </summary>
		// Token: 0x060003A7 RID: 935 RVA: 0x0000FC84 File Offset: 0x0000DE84
		private void SetPagingButtonState()
		{
			if (this.ViewState["currentPage"] != null)
			{
				this.pageIndex = (int)this.ViewState["currentPage"];
			}
			else
			{
				this.pageIndex = 1;
				this.ViewState["currentPage"] = 1;
			}
			if (this.totalPages > 0 && this.totalRecords > 0)
			{
				if (this.pageIndex == 0)
				{
					this.pageIndex = 1;
				}
				int num = this.pageIndex + 1;
				int num2 = this.pageIndex - 1;
				this.btnNext.CommandArgument = num.ToString();
				this.btnPrev.CommandArgument = num2.ToString();
				this.btnLast.CommandArgument = this.totalPages.ToString();
				this.btnPrev.Enabled = true;
				this.btnNext.Enabled = true;
				this.btnLast.Enabled = true;
				this.btnFirst.Enabled = true;
				if (this.pageIndex == this.totalPages)
				{
					this.btnNext.Enabled = false;
					this.btnLast.Enabled = false;
					return;
				}
				if (this.pageIndex == 1)
				{
					this.btnPrev.Enabled = false;
					this.btnFirst.Enabled = false;
				}
			}
		}

		// Token: 0x040001FD RID: 509
		private const string headerLinkStyle = "text-decoration:none;color:black;font-size:12pt;font-family:arial;";

		// Token: 0x040001FE RID: 510
		private const string pagerButtonStyle = "border:1px solid #cccccc;background-color:whitesmoke;font-family:helvetica;font-size:10pt";

		// Token: 0x040001FF RID: 511
		private const string pagerStyle = "alignment:center; font-size:10pt;font-family:arial;border-top:1px solid #666666;margin-top:5px";

		// Token: 0x04000200 RID: 512
		private const string tableAlternatingStyle = "padding:3px;background-color:whitesmoke;font-family:arial;font-size:10pt;";

		// Token: 0x04000201 RID: 513
		private const string tableCellStyle = "padding:3px;background-color:white;font-family:arial;font-size:10pt;";

		// Token: 0x04000202 RID: 514
		private const string tableHeaderStyle = "font-weight:bold; text-align:center;font-family:arial;font-size:12pt;border-bottom:1px solid #666666;";

		// Token: 0x04000203 RID: 515
		private const string CENTER = "center";

		// Token: 0x04000204 RID: 516
		private const string CLASS = "class";

		// Token: 0x04000205 RID: 517
		private const string CURRENT_PAGE = "currentPage";

		// Token: 0x04000206 RID: 518
		private const string LEFT = "left";

		// Token: 0x04000207 RID: 519
		private const string RIGHT = "right";

		// Token: 0x04000208 RID: 520
		private const string SORT_BY = "sortBy";

		// Token: 0x04000209 RID: 521
		private const string STYLE = "style";

		// Token: 0x0400020A RID: 522
		private const string TOTAL_RECORDS = "totalRecords";

		// Token: 0x0400020B RID: 523
		private readonly string tableStyle = string.Empty;

		// Token: 0x0400020C RID: 524
		private string buttonFirstText = " << ";

		// Token: 0x0400020D RID: 525
		private string buttonLastText = " >> ";

		// Token: 0x0400020E RID: 526
		private string buttonNextText = " > ";

		// Token: 0x0400020F RID: 527
		private string buttonPreviousText = " < ";

		// Token: 0x04000210 RID: 528
		private string columnList = string.Empty;

		// Token: 0x04000211 RID: 529
		private string headerLinkCSSClass = string.Empty;

		// Token: 0x04000212 RID: 530
		private string linkOnColumn = string.Empty;

		// Token: 0x04000213 RID: 531
		private string linkToPage = string.Empty;

		// Token: 0x04000214 RID: 532
		private int pageIndex = 1;

		// Token: 0x04000215 RID: 533
		private string pagerButtonCSS = string.Empty;

		// Token: 0x04000216 RID: 534
		private string pagerCSS = string.Empty;

		// Token: 0x04000217 RID: 535
		private int pageSize;

		// Token: 0x04000218 RID: 536
		private string providerName = string.Empty;

		// Token: 0x04000219 RID: 537
		private bool showSort = true;

		// Token: 0x0400021A RID: 538
		private string tableAlternatingCSSClass = string.Empty;

		// Token: 0x0400021B RID: 539
		private string tableCellCSSClass = string.Empty;

		// Token: 0x0400021C RID: 540
		private string tableCSSClass = string.Empty;

		// Token: 0x0400021D RID: 541
		private string tableHeaderCSSClass = string.Empty;

		// Token: 0x0400021E RID: 542
		private string tableName = string.Empty;

		// Token: 0x0400021F RID: 543
		private int totalPages;

		// Token: 0x04000220 RID: 544
		private int totalRecords;

		// Token: 0x04000221 RID: 545
		private List<Where> whereCollection = new List<Where>();

		// Token: 0x04000222 RID: 546
		private string whereExpression = string.Empty;

		// Token: 0x04000223 RID: 547
		private readonly Button btnFirst = new Button();

		// Token: 0x04000224 RID: 548
		private readonly Button btnLast = new Button();

		// Token: 0x04000225 RID: 549
		private readonly Button btnNext = new Button();

		// Token: 0x04000226 RID: 550
		private readonly Button btnPrev = new Button();

		// Token: 0x04000227 RID: 551
		private readonly ArrayList colList = new ArrayList();

		// Token: 0x04000228 RID: 552
		private readonly DropDownList ddlPages = new DropDownList();

		// Token: 0x04000229 RID: 553
		private readonly Label lblRecordCount = new Label();

		// Token: 0x0400022A RID: 554
		private readonly Literal litPagerLabel = new Literal();

		// Token: 0x0400022B RID: 555
		private readonly HtmlTable tbl = new HtmlTable();

		// Token: 0x0400022C RID: 556
		private readonly HtmlTable tblPage = new HtmlTable();

		// Token: 0x0400022D RID: 557
		private readonly HtmlTable tblWrap = new HtmlTable();

		// Token: 0x0400022E RID: 558
		private readonly HtmlTableCell tdBottom = new HtmlTableCell();

		// Token: 0x0400022F RID: 559
		private readonly HtmlTableCell tdTop = new HtmlTableCell();

		// Token: 0x04000230 RID: 560
		private readonly HtmlTableRow trBottom = new HtmlTableRow();

		// Token: 0x04000231 RID: 561
		private readonly HtmlTableRow trTop = new HtmlTableRow();

		// Token: 0x04000232 RID: 562
		private DataTable dataSource;

		// Token: 0x04000233 RID: 563
		private TableSchema.Table schema;

		// Token: 0x04000234 RID: 564
		private string sortBy;

		// Token: 0x04000235 RID: 565
		private string sortDirection = "ASC";

		// Token: 0x04000236 RID: 566
		private HtmlTableCell td;

		// Token: 0x04000237 RID: 567
		private HtmlTableRow tr;
	}
}
