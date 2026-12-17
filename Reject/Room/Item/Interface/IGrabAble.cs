using UnityEngine;

public interface IGrabAble
{
    bool CanGrab { get; }
    bool CanUnGrab => true;
    Transform transform { get; }
    void Grab(Transform hand);
    void UnGrab();
}
