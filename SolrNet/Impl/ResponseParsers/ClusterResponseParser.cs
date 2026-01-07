using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Xml.Linq;
using SolrNet.Utils;

namespace SolrNet.Impl.ResponseParsers
{
	// Token: 0x0200008C RID: 140
	public class ClusterResponseParser<T> : ISolrResponseParser<T>, ISolrAbstractResponseParser<T>
	{
		// Token: 0x06000316 RID: 790 RVA: 0x0000958C File Offset: 0x0000778C
		public void Parse(XDocument xml, AbstractSolrQueryResults<T> results)
		{
			results.Switch(delegate(SolrQueryResults<T> r)
			{
				this.Parse(xml, r);
			}, new Action<SolrMoreLikeThisHandlerResults<T>>(F.DoNothing<SolrMoreLikeThisHandlerResults<T>>));
		}

		// Token: 0x06000317 RID: 791 RVA: 0x000095D0 File Offset: 0x000077D0
		public void Parse(XDocument xml, SolrQueryResults<T> results)
		{
			XElement xelement = xml.Element("response").Elements("arr").FirstOrDefault(X.AttrEq("name", "clusters"));
			if (xelement != null)
			{
				results.Clusters = this.ParseClusterNode(xelement);
			}
		}

		// Token: 0x06000318 RID: 792 RVA: 0x00009640 File Offset: 0x00007840
		private static ICollection<string> GetDocumentList(XElement node)
		{
			return (from d in node.Elements()
			select d.Value).ToList<string>();
		}

		// Token: 0x06000319 RID: 793 RVA: 0x00009684 File Offset: 0x00007884
		public ClusterResults ParseClusterNode(XElement n)
		{
			ClusterResults clusterResults = new ClusterResults();
			foreach (XElement xelement in n.Elements())
			{
				Cluster cluster = new Cluster();
				foreach (XElement xelement2 in xelement.Elements())
				{
					string value = xelement2.Attribute("name").Value;
					if (value == "labels")
					{
						cluster.Label = Convert.ToString(xelement2.Value, CultureInfo.InvariantCulture);
					}
					else if (value == "score")
					{
						cluster.Score = Convert.ToDouble(xelement2.Value, CultureInfo.InvariantCulture);
					}
					else if (value == "docs")
					{
						cluster.Documents = ClusterResponseParser<T>.GetDocumentList(xelement2);
					}
				}
				clusterResults.Clusters.Add(cluster);
			}
			return clusterResults;
		}
	}
}
