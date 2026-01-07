using System;
using System.Xml;

namespace System.Web.UI.WebControls
{
	/// <summary>Represents a data view on an XML node or collection of XML nodes for an <see cref="T:System.Web.UI.WebControls.XmlDataSource" /> control.</summary>
	// Token: 0x02000524 RID: 1316
	public class XmlHierarchicalDataSourceView : HierarchicalDataSourceView
	{
		// Token: 0x060042B1 RID: 17073 RVA: 0x000D97F2 File Offset: 0x000D79F2
		internal XmlHierarchicalDataSourceView(XmlDataSource owner, string viewPath)
		{
			this._owner = owner;
			this._viewPath = viewPath;
		}

		/// <summary>Gets a list of the data items from the underlying data source.</summary>
		/// <returns>An <see cref="T:System.Web.UI.IHierarchicalEnumerable" /> collection of data items based on the hierarchical level of the current view.</returns>
		// Token: 0x060042B2 RID: 17074 RVA: 0x000D9808 File Offset: 0x000D7A08
		public override IHierarchicalEnumerable Select()
		{
			XmlNode xmlDocument = this._owner.GetXmlDocument();
			XmlNodeList nodeList = null;
			if (!string.IsNullOrEmpty(this._viewPath))
			{
				XmlNode xmlNode = xmlDocument.SelectSingleNode(this._viewPath);
				if (xmlNode != null)
				{
					nodeList = xmlNode.ChildNodes;
				}
			}
			else if (this._owner.XPath.Length > 0)
			{
				nodeList = xmlDocument.SelectNodes(this._owner.XPath);
			}
			else
			{
				nodeList = xmlDocument.ChildNodes;
			}
			return new XmlHierarchicalEnumerable(nodeList);
		}

		// Token: 0x0400257D RID: 9597
		private XmlDataSource _owner;

		// Token: 0x0400257E RID: 9598
		private string _viewPath;
	}
}
