using UnityEngine;
using UnityEngine.UI;
using System.Collections;

[System.Serializable]
public class SegmentDisplay {
	public Sprite SegmentEmpty;
	public Sprite SegmentFull;
}

public class UISegmentsDisplay : MonoBehaviour {

//	public SegmentDisplay[] segmentsDisplays;

	public Sprite SegmentEmpty;

	public Sprite SegmentFail;
	public Sprite SegmentHalf;
	public Sprite SegmentFull;



	// Use this for initialization
	void Start () {
		//Init (GameplayController);
	}
	
	// Update is called once per frame
	void Update () {
	
	}

	public void Init(int numSegments) {

	}

	public void Fill(int index, FillType fillType)
	{
		Sprite sp = null;


		switch (fillType) {
		case FillType.Fail:
			sp = SegmentFail;
			break;
		case FillType.Half:
			sp = SegmentHalf;
			break;
		case FillType.Full:
			sp = SegmentFull;
			break;
		}
		if (sp != null) {
			transform.GetChild (index).gameObject.GetComponent<Image> ().sprite = sp;
		}
	}

}

public enum FillType
{
	Fail,
	Half,
	Full



}

