using System;

namespace System.Xml.Serialization
{
	/// <summary>Delegate used by the <see cref="T:System.Xml.Serialization.XmlSerializer" /> class for deserialization of SOAP-encoded XML data types that map to collections or enumerations. </summary>
	/// <param name="collection"></param>
	/// <param name="collectionItems"></param>
	// Token: 0x020001AC RID: 428
	// (Invoke) Token: 0x06001CCA RID: 7370
	public delegate void XmlSerializationCollectionFixupCallback(object collection, object collectionItems);
}
