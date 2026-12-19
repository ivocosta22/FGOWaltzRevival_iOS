using System;
using System.Collections.Generic;
using Dress.Core.Common;
using Dress.PasvSkill;
using Dress.Scenes.Dance.Model;
using UniRx.Toolkit;
using UnityEngine;

namespace Dress.Scenes.Dance.Notes
{
	public class NotePool : ObjectPool<NoteBase>
	{
		private readonly FrameProvider frameProvider;

		private readonly NoteSetting noteSetting;

		private readonly Transform rootTransform;

		private readonly Transform rootPoolTransform;

		private readonly GameObject prefab;

		private readonly Action<NoteBase, bool> onVanished;

		private List<NoteBase> actives;

		public NotePool(FrameProvider frameProvider, NoteSetting noteSetting, Transform rootTransform, Transform rootPoolTransform, GameObject prefab, Action<NoteBase, bool> onVanished)
		{
		}

		protected override NoteBase CreateInstance()
		{
			return null;
		}

		protected override void OnBeforeRent(NoteBase instance)
		{
		}

		protected override void OnBeforeReturn(NoteBase instance)
		{
		}

		public void Create(Note note, NoteBase.NoteType noteType, Sprite inSprite, Sprite ouSprite, float buffTension, float buffPerfect, PasvSkillSetting.PasvSkillType lastPasvSkillType, List<PasvSkillSetting.PasvSkillType> activeSkillTypes, int startOffsetFrame = 0)
		{
		}
	}
}
