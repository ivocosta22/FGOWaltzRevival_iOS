using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Dress.Scenes.Dance.Notes
{
	public static class NoteRaycast
	{
		private static List<RaycastResult> raycastResults;

		private static List<NoteBase> hitList;

		private static List<NoteBase> hitListTmp;

		private static List<NoteBase> allListTmp;

		public static ValueTuple<List<NoteBase>, bool> GetHitNotes(Vector2 pos, Transform noteRootTransform, bool isMultiTap)
		{
			return default(ValueTuple<List<NoteBase>, bool>);
		}
	}
}
