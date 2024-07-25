using EntityGenerator.Core.Abstractions;
using EntityGenerator.Core.Framework.Attributes;

namespace EntityGenerator.Impl;

[Inject<ICommandBinding>]
internal class CommandBinding : ICommandBinding
{

}