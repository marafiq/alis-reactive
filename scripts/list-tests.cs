using System.Collections.Immutable;
using System.Globalization;
using System.Reflection.Metadata;
using System.Reflection.PortableExecutable;
using System.Text;

const string World = "Alis.Reactive.Conformance.World";
const string Mark = "FailsForAttribute";
const string NUnit = "NUnit.Framework";
const string Test = "TestAttribute";
const string Row = "TestCaseAttribute";

if (args.Length != 1 || !File.Exists(args[0]))
{
    Console.Error.WriteLine("usage: dotnet run scripts/list-tests.cs -- <a built Playwright test assembly>");
    Console.Error.WriteLine("Prints each test of the assembly as its promise, its fixture, its method and the folder of its fixture's file in the project, parted by tabs; a [TestCase] row is a test of the promise its first argument holds, its method written as NUnit names the row, with its arguments.");
    return 2;
}

using var file = File.OpenRead(args[0]);
using var assembly = new PEReader(file);
var metadata = assembly.GetMetadataReader();
if (!assembly.TryOpenAssociatedPortablePdb(args[0], path => File.Exists(path) ? File.OpenRead(path) : null, out var symbolsProvider, out _) || symbolsProvider is null)
{
    Console.Error.WriteLine($"{args[0]} has no portable PDB beside it, which holds the file of each fixture; build the project with one.");
    return 2;
}

using var symbolsOwner = symbolsProvider;
var symbols = symbolsOwner.GetMetadataReader();
var project = $"/{metadata.GetString(metadata.GetAssemblyDefinition().Name)}/";
var listed = new List<string>();
var refused = new List<string>();
var types = new ArgumentTypes();

foreach (var typeHandle in metadata.TypeDefinitions)
{
    var type = metadata.GetTypeDefinition(typeHandle);
    foreach (var methodHandle in type.GetMethods())
    {
        var method = metadata.GetMethodDefinition(methodHandle);
        string? promise = null;
        var isATest = false;
        var rows = new List<CustomAttribute>();
        foreach (var attributeHandle in method.GetCustomAttributes())
        {
            var attribute = metadata.GetCustomAttribute(attributeHandle);
            var (space, name) = TypeOf(attribute);
            if (space == NUnit && name == Test) isATest = true;
            if (space == NUnit && name == Row) rows.Add(attribute);
            if (space == World && name == Mark) promise = TextOf(attribute);
        }

        var fixture = $"{metadata.GetString(type.Namespace)}.{metadata.GetString(type.Name)}";
        var named = metadata.GetString(method.Name);
        if (isATest && promise is not null)
            listed.Add($"{promise}\t{fixture}\t{named}\t{FolderOf(type)}");

        foreach (var row in rows)
        {
            var arguments = ArgumentsOf(row);
            var written = arguments.Select(Written).ToList();
            var unwritten = written.IndexOf(null);
            if (arguments is not [{ Value: string first }, ..])
                refused.Add($"{fixture}.{named}: a row's first argument is no promise constant, so the row carries no promise.");
            else if (unwritten >= 0)
                refused.Add($"{fixture}.{named}: the row of '{first}' takes a {arguments[unwritten].Type.Split(',')[0]} as its argument {unwritten + 1}, which this listing does not name as NUnit does; a row's arguments are strings, integers and booleans.");
            else
                listed.Add($"{first}\t{fixture}\t{named}({string.Join(",", written)})\t{FolderOf(type)}");
        }
    }
}

if (refused.Count > 0)
{
    foreach (var refusal in refused.Order(StringComparer.Ordinal)) Console.Error.WriteLine("[list-tests] " + refusal);
    return 2;
}

listed.Sort(StringComparer.Ordinal);
foreach (var line in listed) Console.WriteLine(line);
return 0;

(string Namespace, string Name) TypeOf(CustomAttribute attribute)
{
    var holder = attribute.Constructor.Kind == HandleKind.MemberReference
        ? metadata.GetMemberReference((MemberReferenceHandle)attribute.Constructor).Parent
        : metadata.GetMethodDefinition((MethodDefinitionHandle)attribute.Constructor).GetDeclaringType();
    if (holder.Kind == HandleKind.TypeReference)
    {
        var reference = metadata.GetTypeReference((TypeReferenceHandle)holder);
        return (metadata.GetString(reference.Namespace), metadata.GetString(reference.Name));
    }

    var definition = metadata.GetTypeDefinition((TypeDefinitionHandle)holder);
    return (metadata.GetString(definition.Namespace), metadata.GetString(definition.Name));
}

string FolderOf(TypeDefinition type)
{
    var methods = type.GetMethods().Concat(type.GetNestedTypes().SelectMany(nested => metadata.GetTypeDefinition(nested).GetMethods()));
    var points = methods.SelectMany(method => symbols.GetMethodDebugInformation(method).GetSequencePoints());
    var written = points.Select(point => symbols.GetString(symbols.GetDocument(point.Document).Name).Replace('\\', '/')).First();
    var inTheProject = written.LastIndexOf(project, StringComparison.Ordinal);
    if (inTheProject < 0) throw new InvalidOperationException($"{written} is no file of the project folder {project}.");
    var path = written[(inTheProject + project.Length)..];
    return path.Contains('/') ? path[..path.LastIndexOf('/')] : string.Empty;
}

string? TextOf(CustomAttribute attribute)
{
    var value = metadata.GetBlobReader(attribute.Value);
    value.ReadUInt16();
    return value.ReadSerializedString();
}

ImmutableArray<CustomAttributeTypedArgument<string>> ArgumentsOf(CustomAttribute row)
{
    var fixedArguments = row.DecodeValue(types).FixedArguments;
    return fixedArguments is [{ Type: "Object[]", Value: ImmutableArray<CustomAttributeTypedArgument<string>> spread }] ? spread : fixedArguments;
}

static string? Written(CustomAttributeTypedArgument<string> argument) => (argument.Type, argument.Value) switch
{
    (_, null) => "null",
    ("String", string text) => Quoted(text),
    ("Int32", int number) => number.ToString(CultureInfo.InvariantCulture),
    ("Boolean", bool truth) => truth ? "True" : "False",
    _ => null,
};

static string Quoted(string text)
{
    var written = new StringBuilder("\"");
    foreach (var character in text)
    {
        written.Append(character switch
        {
            '"' => "\\\"",
            '\\' => "\\\\",
            '\0' => "\\0",
            '\a' => "\\a",
            '\b' => "\\b",
            '\f' => "\\f",
            '\n' => "\\n",
            '\r' => "\\r",
            '\t' => "\\t",
            '\v' => "\\v",
            '\x0085' or '\x2028' or '\x2029' => $"\\x{(int)character:X4}",
            _ => character.ToString(),
        });
    }

    return written.Append('"').ToString();
}

internal sealed class ArgumentTypes : ICustomAttributeTypeProvider<string>
{
    public string GetPrimitiveType(PrimitiveTypeCode typeCode) => typeCode.ToString();

    public string GetSystemType() => "Type";

    public string GetSZArrayType(string elementType) => elementType + "[]";

    public string GetTypeFromDefinition(MetadataReader reader, TypeDefinitionHandle handle, byte rawTypeKind) => reader.GetString(reader.GetTypeDefinition(handle).Name);

    public string GetTypeFromReference(MetadataReader reader, TypeReferenceHandle handle, byte rawTypeKind) => reader.GetString(reader.GetTypeReference(handle).Name);

    public string GetTypeFromSerializedName(string name) => name;

    public PrimitiveTypeCode GetUnderlyingEnumType(string type) => PrimitiveTypeCode.Int32;

    public bool IsSystemType(string type) => type == "Type";
}
