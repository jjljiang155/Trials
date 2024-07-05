using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class IEditorGoButton : MonoBehaviour
{
    public abstract void Go();

    public virtual string GoButtonText => "Go!";
}
