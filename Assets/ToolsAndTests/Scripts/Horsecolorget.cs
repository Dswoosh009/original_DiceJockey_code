using UnityEngine;
using System.Collections;


[SerializeField]

public class Horsecolorget : MonoBehaviour
{

	

	public Material[] materials;


	void Start()
	{

		this.GetComponent<MeshRenderer>().materials[0] =  materials[PlayerPrefs.GetInt("Selectedhorse")] ;
		// Load last selected color by ID




	}
}
