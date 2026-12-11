namespace Fb2.Document.LoadingOptions;

/// <summary>
/// Specifies a set of options to use with <see cref="Fb2Document.Load(System.IO.Stream, Fb2StreamLoadingOptions?)"/> and <see cref="Fb2Document.LoadAsync(System.IO.Stream, Fb2StreamLoadingOptions?)"/>.
/// </summary>
/// <param name="LoadUnsafeElements">Indicates if Unsafe elements should be loaded. Optional, <see langword="true"/> by default.</param>
/// <param name="LoadNamespaceMetadata">Indicates if <see cref="Models.Base.Fb2Node.NodeMetadata"/> should be loaded. Optional, <see langword="true"/> by default.</param>
public record Fb2LoadingOptions(bool LoadUnsafeElements = true, bool LoadNamespaceMetadata = true);