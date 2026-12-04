import sys
import json
import numpy as np
import skfuzzy as fuzz
from skfuzzy import control as ctrl

def hitung_fuzzy(nilai_ind, nilai_pnj):
    # 1. Variabel Input & Output (Skala 0 - 100)
    industri = ctrl.Antecedent(np.arange(0, 101, 1), 'industri')
    pnj = ctrl.Antecedent(np.arange(0, 101, 1), 'pnj')
    akhir = ctrl.Consequent(np.arange(0, 101, 1), 'akhir')

    # 2. Fungsi Keanggotaan (Kurang, Cukup, Baik)
    for var in [industri, pnj, akhir]:
        var['kurang'] = fuzz.trapmf(var.universe, [0, 0, 50, 65])
        var['cukup']  = fuzz.trimf(var.universe, [55, 72.5, 85])
        var['baik']   = fuzz.trapmf(var.universe, [75, 88, 100, 100])

    # 3. Rule Base (Komposisi 60% Industri & 40% PNJ)
    rules = [
        ctrl.Rule(industri['baik'] & pnj['baik'], akhir['baik']),
        ctrl.Rule(industri['baik'] & pnj['cukup'], akhir['baik']),
        ctrl.Rule(industri['baik'] & pnj['kurang'], akhir['cukup']),
        
        ctrl.Rule(industri['cukup'] & pnj['baik'], akhir['baik']),
        ctrl.Rule(industri['cukup'] & pnj['cukup'], akhir['cukup']),
        ctrl.Rule(industri['cukup'] & pnj['kurang'], akhir['kurang']),
        
        ctrl.Rule(industri['kurang'] & pnj['baik'], akhir['cukup']),
        ctrl.Rule(industri['kurang'] & pnj['cukup'], akhir['kurang']),
        ctrl.Rule(industri['kurang'] & pnj['kurang'], akhir['kurang']),
    ]

    # 4. Sistem Inferensi Mamdani & Simulasi
    sistem_ctrl = ctrl.ControlSystem(rules)
    simulasi = ctrl.ControlSystemSimulation(sistem_ctrl)

    simulasi.input['industri'] = nilai_ind
    simulasi.input['pnj'] = nilai_pnj
    simulasi.compute()

    skor_fuzzy = round(float(simulasi.output['akhir']), 2)
    
    # Konversi ke Huruf Mutu
    if skor_fuzzy >= 80:
        grade = "A"
    elif skor_fuzzy >= 70:
        grade = "B"
    elif skor_fuzzy >= 60:
        grade = "C"
    else:
        grade = "D"

    return {"skor_akhir": skor_fuzzy, "grade": grade}

if __name__ == "__main__":
    # Dipanggil dari VB.NET: python fuzzy_mamdani.py <nilai_ind> <nilai_pnj>
    ind_in = float(sys.argv[1])
    pnj_in = float(sys.argv[2])
    hasil = hitung_fuzzy(ind_in, pnj_in)
    print(json.dumps(hasil))