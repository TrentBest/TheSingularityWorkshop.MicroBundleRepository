using System.Security.Cryptography;
using TheSingularityWorkshop.MicroBundleDomain;
using TheSingularityWorkshop.MicroBundleRepository.Core;
using TheSingularityWorkshop.MicroBundleRepository.FSM_COS;
using Xunit;

namespace TheSingularityWorkshop.MicroBundleRepository.FSM_COS.Tests;

public sealed class AssemblyMicroBundleArtifactMaterializerTests
{
    [Fact]
    public void Materialize_uses_expected_runtime_id_not_repository_storage_id()
    {
        var assemblyPath = typeof(AssemblyMicroBundleArtifactMaterializerTests).Assembly.Location;
        var bytes = File.ReadAllBytes(assemblyPath);
        var address = Address(700, bytes);
        var artifact = new MicroBundleArtifact(address, bytes);

        var bundle = new AssemblyMicroBundleArtifactMaterializer().Materialize(artifact, 987654);

        Assert.Equal(987654UL, bundle.Id);
        Assert.Equal(987654UL, bundle.Descriptor.Id);
    }

#if WORKSHOP_USE_REPOSITORY_SOURCES
    [Fact]
    public void Materialize_portable_discovers_domain_id_without_a_preassigned_numeric_id()
    {
        var assemblyPath = typeof(AssemblyMicroBundleArtifactMaterializerTests).Assembly.Location;
        var bytes = File.ReadAllBytes(assemblyPath);
        var artifact = new MicroBundleArtifact(Address(700, bytes, "2.1.0"), bytes);
        var expected = new PortableMicroBundleReference("workshop:portable/materializer-fixture", "2.1.0");

        var bundle = new AssemblyMicroBundleArtifactMaterializer().Materialize(artifact, expected);

        Assert.Equal(987655UL, bundle.Id);
        Assert.Equal(expected.Ontology, bundle.PortableIdentity.Ontology);
        Assert.Equal(expected.Version, bundle.Descriptor.Version);
    }

    [Fact]
    public void Materialize_portable_rejects_a_different_ontology_or_version()
    {
        var assemblyPath = typeof(AssemblyMicroBundleArtifactMaterializerTests).Assembly.Location;
        var bytes = File.ReadAllBytes(assemblyPath);
        var artifact = new MicroBundleArtifact(Address(700, bytes, "2.1.0"), bytes);
        var expected = new PortableMicroBundleReference("workshop:portable/not-the-fixture", "2.1.0");

        var error = Assert.Throws<InvalidOperationException>(
            () => new AssemblyMicroBundleArtifactMaterializer().Materialize(artifact, expected));

        Assert.Contains("does not contain exactly one", error.Message);
    }

    [Fact]
    public void Materialize_portable_rejects_a_digest_pin_that_differs_from_verified_bytes()
    {
        var assemblyPath = typeof(AssemblyMicroBundleArtifactMaterializerTests).Assembly.Location;
        var bytes = File.ReadAllBytes(assemblyPath);
        var artifact = new MicroBundleArtifact(Address(700, bytes, "2.1.0"), bytes);
        var expected = new PortableMicroBundleReference(
            "workshop:portable/materializer-fixture",
            "2.1.0",
            new string('a', 64));

        var error = Assert.Throws<InvalidOperationException>(
            () => new AssemblyMicroBundleArtifactMaterializer().Materialize(artifact, expected));

        Assert.Contains("does not match the SHA-256 pinned", error.Message);
    }

    [Fact]
    public void Materialize_portable_rejects_artifact_address_version_mismatch()
    {
        var assemblyPath = typeof(AssemblyMicroBundleArtifactMaterializerTests).Assembly.Location;
        var bytes = File.ReadAllBytes(assemblyPath);
        var artifact = new MicroBundleArtifact(
            new MicroBundleArtifactAddress(700, "1.0.0", Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant()),
            bytes);
        var expected = new PortableMicroBundleReference("workshop:portable/materializer-fixture", "2.1.0");

        var error = Assert.Throws<InvalidOperationException>(
            () => new AssemblyMicroBundleArtifactMaterializer().Materialize(artifact, expected));

        Assert.Contains("does not match exact portable version", error.Message);
    }
#endif

    [Fact]
    public void Materialize_rejects_an_expected_runtime_id_not_present_in_the_assembly()
    {
        var assemblyPath = typeof(AssemblyMicroBundleArtifactMaterializerTests).Assembly.Location;
        var bytes = File.ReadAllBytes(assemblyPath);
        var artifact = new MicroBundleArtifact(Address(700, bytes), bytes);

        var error = Assert.Throws<InvalidOperationException>(
            () => new AssemblyMicroBundleArtifactMaterializer().Materialize(artifact, 123456));

        Assert.Contains("runtime ID 123456", error.Message);
    }

    [Fact]
    public void Materialize_rejects_non_assembly_artifact_bytes()
    {
        var bytes = new byte[] { 1, 2, 3, 4 };
        var artifact = new MicroBundleArtifact(Address(700, bytes), bytes);

        var error = Assert.Throws<InvalidOperationException>(
            () => new AssemblyMicroBundleArtifactMaterializer().Materialize(artifact, 987654));

        Assert.Contains("valid managed .NET assembly", error.Message);
        Assert.IsType<BadImageFormatException>(error.InnerException);
    }

    private static MicroBundleArtifactAddress Address(ulong storageId, byte[] bytes, string version = "1.0.0") =>
        new(storageId, version, Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant());
}

public sealed class MaterializerFixtureBundle : IMicroBundle
{
    public MicroBundleDescriptor Descriptor { get; } = new(987654, "1.0.0");
    public ulong Id => Descriptor.Id;
    public IReadOnlyList<MicroBundleDependencyRequest> Dependencies { get; } =
        Array.Empty<MicroBundleDependencyRequest>();

    public void Load(IMicroBundleLoadContext context) { }

    public bool Arbitrate(IMicroBundleArbitrationContext context, int roundIndex) => false;
}


#if WORKSHOP_USE_REPOSITORY_SOURCES
public sealed class PortableMaterializerFixtureBundle : IPortableMicroBundle
{
    public MicroBundleDescriptor Descriptor { get; } = new(987655, "2.1.0");
    public ulong Id => Descriptor.Id;
    public PortableMicroBundleReference PortableIdentity { get; } =
        new("workshop:portable/materializer-fixture", "2.1.0");
    public IReadOnlyList<PortableMicroBundleDependency> PortableDependencies { get; } =
        Array.Empty<PortableMicroBundleDependency>();
    public IReadOnlyList<MicroBundleDependencyRequest> Dependencies { get; } =
        Array.Empty<MicroBundleDependencyRequest>();

    public void Load(IMicroBundleLoadContext context) { }

    public bool Arbitrate(IMicroBundleArbitrationContext context, int roundIndex) => false;
}
#endif
