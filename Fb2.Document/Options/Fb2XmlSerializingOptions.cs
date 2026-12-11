using System.Xml.Linq;

namespace Fb2.Document.SerializingOptions;

/// <summary>
/// Specifies a set of options to use with <see cref="Fb2Document.ToXml(Fb2XmlSerializingOptions?)"/> and <see cref="Fb2Document.ToXmlString(Fb2XmlSerializingOptions?)"/>.
/// </summary>
/// <param name="SerializeUnsafeElements">Indicates if Unsafe elements should be serialized. Optional, <see langword="true"/> by default.</param>
/// <param name="XDeclaration"> <see cref="System.Xml.Linq.XDeclaration"/> to use for <see cref="XDocument"/> creation during serialization. Optional, <see langword="null"/> by default. </param>
public record Fb2XmlSerializingOptions(bool SerializeUnsafeElements = true, XDeclaration? XDeclaration = null);