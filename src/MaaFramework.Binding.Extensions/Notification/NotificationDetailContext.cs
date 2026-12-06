using System.Text.Json.Serialization;

namespace MaaFramework.Binding.Notification;

/// <inheritdoc cref="JsonSerializerContext"/>
[JsonSerializable(typeof(ResourceLoadingDetail))]
[JsonSerializable(typeof(ControllerActionDetail))]
[JsonSerializable(typeof(TaskerTaskDetail))]
[JsonSerializable(typeof(NodeTransitionDetail))]
[JsonSerializable(typeof(ContextTaskDetail))]
[JsonSerializable(typeof(PipelineNodeDetail))]
[JsonSerializable(typeof(RecognitionNodeDetail))]
[JsonSerializable(typeof(ActionNodeDetail))]
[JsonSerializable(typeof(NodeNextListDetail))]
[JsonSerializable(typeof(NodeRecognitionDetail))]
[JsonSerializable(typeof(NodeActionDetail))]
[JsonSerializable(typeof(NodeWaitFreezesDetail))]
[JsonSerializable(typeof(string))]
public partial class NotificationDetailContext : JsonSerializerContext;
