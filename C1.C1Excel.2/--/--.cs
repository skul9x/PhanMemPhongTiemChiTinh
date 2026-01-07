using System;
using System.Collections;
using System.Globalization;

namespace \u0017\u0004\u0002
{
	// Token: 0x02000004 RID: 4
	internal class \u0088\u0004\u0002
	{
		// Token: 0x06000005 RID: 5 RVA: 0x00004060 File Offset: 0x00000860
		internal static void \u0082\u0005\u0002(Hashtable htDesc, Hashtable htCat, Hashtable htGetStr, Hashtable htForms)
		{
			\u0088\u0004\u0002.\u0082\u0005\u0002(htDesc, htCat, htGetStr, htForms, CultureInfo.CurrentCulture.Name);
		}

		// Token: 0x06000006 RID: 6 RVA: 0x00004078 File Offset: 0x00000878
		internal static void \u0082\u0005\u0002(Hashtable htDesc, Hashtable htCat, Hashtable htGetStr, Hashtable htForms, string locale)
		{
			if (locale.StartsWith("ja"))
			{
				htDesc.Add("Gets or sets limits on sheet size and number of styles allowed per workbook.", "ワークブックに設定できるシートのサイズと数を示すモードを取得または設定します。");
				htDesc.Add("Specifies whether the component should preserve formulas when loading and saving XLS/XLSX files.", "XLS/XLSXファイルの読み込み時および保存時にコンポーネントが数式を保持するかどうかを指定します。");
				htGetStr.Add("About C1Excel...", "C1Excel のバージョン情報...");
				htGetStr.Add("Cannot save book without any visible sheets.", "表示されるシートがないブックを保存することはできません。");
				htGetStr.Add("Cannot save empty book (need at least one sheet).", "空のブックを保存することはできません（少なくとも1つのシートが必要です）。");
				htGetStr.Add("Cannot seek to end of stream.", "ストリームの末尾をシークすることができません。");
				htGetStr.Add("Cannot set stream length.", "ストリームの長さを設定できません。");
				htGetStr.Add("Column belongs to another sheet.", "列は既に他のシートのメンバです。");
				htGetStr.Add("Column is already a member of this sheet.", "列は既にこのシートのメンバです。");
				htGetStr.Add("Failed to create storage file.", "ストレージファイルの作成に失敗しました。");
				htGetStr.Add("Failed to create stream.", "ストリームの作成に失敗しました。");
				htGetStr.Add("Failed to open storage file.", "ストレージファイルのオープンに失敗しました。");
				htGetStr.Add("Failed to open stream.", "ストリームのオープンに失敗しました。");
				htGetStr.Add("Invalid file format.", "ファイルフォーマットが無効です。");
				htGetStr.Add("Invalid parameter in XLSheet ctor ('book' must be non-null).", "XLSheet コンストラクタ内の引数が無効です（'book' は null 以外でなければなりません）。");
				htGetStr.Add("Invalid parameter in XLStyle ctor ('book' must be non-null).", "XLStyle コンストラクタ内の引数が無効です（'book' は null 以外でなければなりません）。");
				htGetStr.Add("Invalid sheet name.", "シート名が無効です。");
				htGetStr.Add("Maximum number of columns exceeded ({0:N0}).", "列の最大数が {0:N0} を超えました。");
				htGetStr.Add("Maximum number of rows exceeded ({0:N0}).", "行の最大数が {0:N0} を超えました。");
				htGetStr.Add("Row belongs to another sheet.", "行は既に他のシートのメンバです。");
				htGetStr.Add("Row is already a member of this sheet.", "行は既にこのシートのメンバです。");
				htGetStr.Add("Sheet belongs to another book.", "シートがブック内に存在しません。");
				htGetStr.Add("Sheet is already a member of this book.", "シートは既にブック内に存在します。");
				htGetStr.Add("Sheet names must be unique.", "シート名は一意でなければなりません。");
				htGetStr.Add("This sheet name is already in use.", "このシート名は既に使われています。");
				htGetStr.Add("This file cannot be read because it is password-protected.", "このファイルはパスワードで保護されているため読み込むことができません。");
				htGetStr.Add("Sheet '{0}' not found.", "シート '{0}' が見つかりません。");
				htGetStr.Add("Graphic canvas shape is already a member of this sheet.", "画像は既にシートに存在します。");
				htGetStr.Add("Invalid Excel OpenXml file (*.xlsx).", "Excel OpenXml ファイルの形式が正しくありません。");
				return;
			}
			htGetStr.Add("Invalid sheet name.", "This sheet name is invalid (must be between 1 and 31 characters and not contain any of the following characters: : * [ ] / \\ or ?.");
		}
	}
}
