using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class UIScreenTransitionEffect : MonoBehaviour {


	public string scene;



	// Use this for initialization
	void Start () {
	
	}

	// function start() { }
	// Update is called once per frame
	void Update () {
	}


	public void ChangeScreen(){
		if (UIController.Instance != null) {
			UIController.Instance.Transition ();
		}
	}

	public void End(){
		gameObject.SetActive (false);
	}

	public void StartLoad() {

//		GameObject[] gas = UnityEngine.Object.FindObjectsOfType<GameObject> ();

		Scene sc = SceneManager.GetActiveScene();
		GameObject[] gas = sc.GetRootGameObjects();

		foreach (GameObject ga in gas) {
			if (
				!ga.name.StartsWith(gameObject.name)
				&& 
				!ga.name.Equals("EventSystem")
			) {
//				ga.SetActive (false);
				Destroy(ga);
			}
		}

		Invoke ("s", 0.01f);
	}

	void s()
	{
		SceneController.Instance.LoadScene(scene);
	}

}
