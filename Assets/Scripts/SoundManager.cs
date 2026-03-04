
using UnityEngine;
public class SoundManager : MonoBehaviour
{
    private const string PLAYER_PREFS_SOUND_EFFECTS_VOLUME = "SoundEffectsVolume";// key de luu do am cua am thanh trong PlayerPrefs
    public static SoundManager Instance { get; private set; }
    [SerializeField] private AudioClipSO audioClipSO;
    private float volume = 1f;
    private void Awake()
    {
        Instance = this;
        volume = PlayerPrefs.GetFloat(PLAYER_PREFS_SOUND_EFFECTS_VOLUME, 1f);// lay do am cua am thanh tu PlayerPrefs, neu chua co thi su dung gia tri mac dinh la 1
    }
    private  void Start()
    {
        DeliveryManager.Instance.OnRecipeFailed += DeliveryManager_OnRecipeFailed;// dang ky su kien giao hang that bai
        DeliveryManager.Instance.OnRecipeSuccess += DeliveryManager_OnRecipeSuccess;// dang ky su kien giao hang thanh cong
        CuttingCounter.OnAnyCut += CuttingCounter_OnAnyCut;// dang ky su kien cat mon an tren counter
        PlayerCtrl.Instance.OnPickedSomething += PlayerCtrl_OnPickedSomething;// dang ky su kien nhan vat the
        BaseCounter.OnAnyObjectPlacedHere += BaseCounter_OnAnyObjectPlacedHere;// dang ky su kien dat vat the tren counter
        TrashCounter.OnAnyObjectTrashed += TrashCounter_OnAnyObjectTrashed;// dang ky su kien xoa vat the tren counter
    }

    private void TrashCounter_OnAnyObjectTrashed(object sender, System.EventArgs e)
    {
        TrashCounter trashCounter = sender as TrashCounter;// lay counter ma nguoi choi xoa vat the tren
        PlaySound(audioClipSO.trash, trashCounter.transform.position);// chay am thanh xoa vat the tren counter tai vi tri counter ma nguoi choi xoa vat the tren
    }

    private void BaseCounter_OnAnyObjectPlacedHere(object sender, System.EventArgs e)
    {
        BaseCounter baseCounter = sender as BaseCounter;// lay counter ma nguoi choi dat vat the len
        PlaySound(audioClipSO.objectDrop, baseCounter.transform.position);// chay am thanh dat vat the tren counter tai vi tri counter ma nguoi choi dat vat the len
    }

    private void PlayerCtrl_OnPickedSomething(object sender, System.EventArgs e)
    {
        PlaySound(audioClipSO.objectPickup, PlayerCtrl.Instance.transform.position);// chay am thanh nhan vat the tai vi tri nguoi choi voi do am la 0.5
    }

    private void CuttingCounter_OnAnyCut(object sender, System.EventArgs e)
    {
        //Debug.Log(transform.position);// in ra transform cua doi tuong SoundManager de kiem tra xem su kien cat mon an tren counter co duoc goi hay khong
        CuttingCounter cuttingCounter = sender as CuttingCounter;// lay counter ma nguoi choi dang cat mon an
        PlaySound(audioClipSO.chop, cuttingCounter.transform.position);// chay am thanh cat mon an tai vi tri counter ma nguoi choi dang cat mon an
    }

    private void DeliveryManager_OnRecipeSuccess(object sender, System.EventArgs e)
    {

        PlaySound(audioClipSO.deliverySuccess, DeliveryCounter.Instance.transform.position);// chay am thanh giao hang thanh cong tai vi tri camera voi do am la 0.5
    }

    private void DeliveryManager_OnRecipeFailed(object sender, System.EventArgs e)
    {
        PlaySound(audioClipSO.deliveryFail, DeliveryCounter.Instance.transform.position);// chay am thanh giao hang that bai tai vi tri camera voi do am la 0.5
    }
    private void PlaySound(AudioClip[] audioClipArray, Vector3 position, float volume = 1.5f)// ham nay se duoc goi khi co su kien giao hang thanh cong hoac that bai, ham nay se chay mot trong cac am thanh trong mang am thanh truyen vao
    {
        PlaySound(audioClipArray[Random.Range(0, audioClipArray.Length)], position, volume);
    }

    private void PlaySound(AudioClip audioClip, Vector3 position, float volumeMultiplier)// ham nay se duoc goi khi co su kien giao hang thanh cong hoac that bai, ham nay se chay am thanh truyen vao
    {
        AudioSource.PlayClipAtPoint(audioClip, position, volumeMultiplier * volume);// chay am thanh tai vi tri truyen vao voi do am la do am truyen vao nhan voi do am cua SoundManager
    }
    public void PlayFootstepsSound(Vector3 position, float volume)// ham nay se duoc goi khi nguoi choi di chuyen, ham nay se chay am thanh buoc chan tai vi tri nguoi choi voi do am truyen vao
    {
        PlaySound(audioClipSO.footStep, position, volume);
    }
    public void PlayCountdownSound(Vector3 position)
    {
        PlaySound(audioClipSO.warning, position);
    }
    public void PlayWarningSound(Vector3 position)
    {
        PlaySound(audioClipSO.warning, position);
    }
    public void ChangeVolume()
    {
        volume += 0.1f;// tang do am len 0.1
        if(volume > 1f){
            volume = 0f;// neu do am lon hon 1 thi dat lai do am ve 0
        }
        PlayerPrefs.SetFloat(PLAYER_PREFS_SOUND_EFFECTS_VOLUME, volume);// luu do am hien tai vao PlayerPrefs de co the lay lai do am khi load lai game
        PlayerPrefs.Save();// luu PlayerPrefs
    }
    public float GetVolume()
    {
        return volume;// tra ve do am hien tai
    }
}
