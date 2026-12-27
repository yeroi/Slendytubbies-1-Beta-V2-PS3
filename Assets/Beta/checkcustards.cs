using System;
using UnityEngine;


[Serializable]
public class checkcustards : MonoBehaviour {
	public GameObject[] gos;

	public virtual void Start()
	{
		gos = GameObject.FindGameObjectsWithTag("Paper");
	}

	public virtual void Update()
	{
		gos = GameObject.FindGameObjectsWithTag("Paper");
		if (gos.Length == 10)
		{
			UnityEngine.Object.DestroyObject(gameObject);
		}
	}

	public virtual void Main()
	{
	}
}