using VContainer.Unity;
using UnityEngine;
using Utils;
using VContainer;

public class ChannelController : MonoBehaviour
{
    private const int CHANNEL_OFFSET = 200;
    private int channelCount;
    private IObjectResolver resolver;
    
    [SerializeField] private SerializableDictionary<string, Channel> channelList;
    
    [Inject]
    private void Configure(IObjectResolver resolver)
    {
        this.resolver = resolver;
    }
    
    public Channel Create(Channel channel)
    {
        channelCount++;
        Vector3 channelPosition = transform.position + new Vector3(channelCount * CHANNEL_OFFSET, 0, 0);
        var newChannel = Instantiate(channel,channelPosition,Quaternion.identity,transform);
        resolver.InjectGameObject(newChannel.gameObject);
        return newChannel;
    }
    
    public void Destroy(Channel channel)
    {
        channelCount--;
        Destroy(channel.gameObject);
    }

    public bool TryGetValue(string key, out Channel channel)
    {
        return channelList.TryGetValue(key, out channel);
    }
}