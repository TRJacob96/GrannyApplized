using System;
using System.Collections;
using UnityEngine;

// Not used by any scene or prefab in this project (confirmed by GUID search). Its old GUITexture field was
// removed from Unity, so the class is kept here only as dead, harmless code: it no longer references a
// removed type, but it does nothing either.
[Serializable]
public class movHead : MonoBehaviour
{
	public Texture headR;

	public Texture headL;

	private bool headMove;

	public virtual IEnumerator Start()
	{
		yield return new WaitForSeconds(10f);
		yield return new WaitForSeconds(10f);
		headMove = true;
	}

	public virtual void Update()
	{
		if (headMove)
		{
			headMove = false;
			StartCoroutine(moveHead());
		}
	}

	public virtual IEnumerator moveHead()
	{
		yield return new WaitForSeconds(10f);
		yield return new WaitForSeconds(10f);
		headMove = true;
	}
}
