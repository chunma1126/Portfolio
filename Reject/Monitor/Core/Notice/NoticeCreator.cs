using MessagePipe;
using UnityEngine;
using VContainer;
using System;

public class NoticeCreator : MonoBehaviour
{
    private IDisposable createNoticeDisposable;
    
    [Header("Notice info")]
    [SerializeField] private RectTransform noticeParent;
    [SerializeField] private Notice notice;
    [SerializeField] private Sprite defaultNoticeIcon;
    
    [Inject]
    private void Configure(ISubscriber<NoticeData> subscriber)
    {
        createNoticeDisposable = subscriber.Subscribe(HandleCreateNotice);
    }
    
    private void OnDestroy()
    {
        createNoticeDisposable?.Dispose();
    }
    
    private void HandleCreateNotice(NoticeData noticeData)
    {
        var newNotice = Instantiate(notice, noticeParent);
        noticeData.noticeImage ??= defaultNoticeIcon;
        
        newNotice.Init(noticeData);
    }
}