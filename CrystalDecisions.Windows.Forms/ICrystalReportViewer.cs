using System;

namespace CrystalDecisions.Windows.Forms
{
	// Token: 0x0200000A RID: 10
	public interface ICrystalReportViewer
	{
		// Token: 0x17000026 RID: 38
		// (get) Token: 0x06000096 RID: 150
		// (set) Token: 0x06000097 RID: 151
		bool DisplayBackgroundEdge { get; set; }

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x06000098 RID: 152
		// (set) Token: 0x06000099 RID: 153
		string ViewTimeSelectionFormula { get; set; }

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x0600009A RID: 154
		// (set) Token: 0x0600009B RID: 155
		string SelectionFormula { get; set; }

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x0600009C RID: 156
		// (set) Token: 0x0600009D RID: 157
		int ActiveViewIndex { get; set; }

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x0600009E RID: 158
		int ViewCount { get; }

		// Token: 0x0600009F RID: 159
		void CloseView(object viewURI);

		// Token: 0x060000A0 RID: 160
		void PrintReport();

		// Token: 0x060000A1 RID: 161
		void RefreshReport();

		// Token: 0x060000A2 RID: 162
		void ShowFirstPage();

		// Token: 0x060000A3 RID: 163
		void ShowNextPage();

		// Token: 0x060000A4 RID: 164
		void ShowPreviousPage();

		// Token: 0x060000A5 RID: 165
		void ShowLastPage();

		// Token: 0x060000A6 RID: 166
		void ShowNthPage(int PageNumber);

		// Token: 0x060000A7 RID: 167
		bool SearchForText(string text);

		// Token: 0x060000A8 RID: 168
		void Zoom(int ZoomLevel);

		// Token: 0x060000A9 RID: 169
		int GetCurrentPageNumber();
	}
}
