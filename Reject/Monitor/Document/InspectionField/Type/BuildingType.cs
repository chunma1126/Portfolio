using System;

[Flags]
public enum BuildingType
{
    Residential,      // 거주 구역
    Distribution,       // 배급소
    Medical,          // 의료소
    WaterTreatment,   // 정수 시설
    PowerPlant,        // 발전소
    AdminBranch,      // 관리국 지부
    ResidentCenter,   // 거주민 센터
}