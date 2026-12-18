<template>
  <div class="animate-fade-in">
    <!-- Header -->
    <div class="flex items-center justify-between mb-6">
      <div>
        <h1 class="page-title">Gimnasios</h1>
        <p class="page-subtitle hidden sm:block">Administración de gimnasios</p>
      </div>
      <div class="flex items-center gap-3">
        <AppButton 
          variant="secondary" 
          @click="router.push('/dashboard')"
          class="md:px-4 px-2.5 !rounded-xl md:!rounded-lg"
        >
          <svg class="w-5 h-5 md:w-3 md:h-3" fill="none" viewBox="0 0 24 24" stroke="currentColor" stroke-width="3">
            <path stroke-linecap="round" stroke-linejoin="round" d="M10.5 19.5L3 12m0 0l7.5-7.5M3 12h18" />
          </svg>
          <span class="hidden md:inline ml-1 text-[10px] font-black uppercase tracking-[0.2em]">Volver</span>
        </AppButton>

        <AppButton @click="openCreateModal" class="md:px-4 px-2.5 !rounded-xl md:!rounded-lg">
          <svg class="w-5 h-5 md:w-4 md:h-4" fill="none" viewBox="0 0 24 24" stroke="currentColor" stroke-width="2.5">
            <path stroke-linecap="round" stroke-linejoin="round" d="M12 4v16m8-8H4" />
          </svg>
          <span class="hidden md:inline ml-1">Crear gimnasio</span>
        </AppButton>
      </div>
    </div>

    <LoadingSpinner v-if="loading" />

    <div v-else-if="gyms.length === 0" class="card text-center py-8">
      <p class="text-dark-400">No hay gimnasios registrados.</p>
    </div>

    <template v-else>
      <!-- Mobile Cards -->
      <div v-if="isMobile" class="space-y-3">
        <div v-for="gym in gyms" :key="gym.id" class="p-4 rounded-2xl bg-dark-900/40 border border-dark-800/50" :class="{ 'opacity-50': !gym.activo }">
          <div class="flex items-center gap-3 mb-3">
            <img v-if="gym.logoUrl" :src="gym.logoUrl" alt="" class="w-10 h-10 rounded object-cover bg-dark-900" />
            <div v-else class="w-10 h-10 rounded bg-dark-900 border border-dark-700 shrink-0" />
            <div class="flex-1 min-w-0">
              <p class="font-semibold text-white text-sm truncate">{{ gym.nombre }}</p>
              <div class="flex items-center gap-2 mt-0.5">
                <p class="text-[11px] text-dark-500 truncate">{{ gym.duenoNombreApellido }}</p>
                <span class="text-[9px] px-1.5 py-0.5 rounded-md bg-blue-500/10 text-blue-400 font-bold">{{ gym.moneda }}</span>
                <span :class="gym.veRutinas ? 'bg-emerald-500/10 text-emerald-400' : 'bg-red-500/10 text-red-400'" class="text-[9px] px-1.5 py-0.5 rounded-md font-bold">{{ gym.veRutinas ? 'Ve Rutinas' : 'No Rutinas' }}</span>
              </div>
            </div>
            <span :class="gym.activo ? 'badge-success' : 'badge-danger'" class="text-[10px] shrink-0">{{ gym.activo ? 'Activo' : 'Inactivo' }}</span>
          </div>
          <div class="flex items-center justify-between">
            <div class="flex items-center gap-2">
              <span class="w-4 h-4 rounded border border-dark-700" :style="{ backgroundColor: gym.colorPrincipalHex }" />
              <span class="text-xs text-dark-400">{{ gym.colorPrincipalHex }}</span>
            </div>
            <div class="flex items-center gap-2">
              <button class="btn-secondary btn-sm text-xs" @click="openEditModal(gym)">Editar</button>
              <button class="btn-secondary btn-sm text-xs" @click="toggleGym(gym)">
                {{ gym.activo ? 'Desactivar' : 'Activar' }}
              </button>
            </div>
          </div>
        </div>
      </div>

      <!-- Desktop Table -->
      <div v-else class="overflow-x-auto rounded-xl border border-dark-700/50">
        <table class="w-full text-sm text-left">
          <thead class="bg-dark-800/80 border-b border-dark-700">
            <tr>
              <th class="px-4 py-3 text-xs font-semibold text-dark-400 uppercase tracking-wider">Gimnasio</th>
              <th class="px-4 py-3 text-xs font-semibold text-dark-400 uppercase tracking-wider">Dueño</th>
              <th class="px-4 py-3 text-xs font-semibold text-dark-400 uppercase tracking-wider">Moneda</th>
              <th class="px-4 py-3 text-xs font-semibold text-dark-400 uppercase tracking-wider">Color</th>
              <th class="px-4 py-3 text-xs font-semibold text-dark-400 uppercase tracking-wider">Rutinas</th>
              <th class="px-4 py-3 text-xs font-semibold text-dark-400 uppercase tracking-wider">Estado</th>
              <th class="px-4 py-3 text-xs font-semibold text-dark-400 uppercase tracking-wider text-right">Acciones</th>
            </tr>
          </thead>
          <tbody>
            <tr v-for="gym in gyms" :key="gym.id" class="border-b border-dark-800 hover:bg-dark-800/40 transition-colors" :class="{ 'opacity-50': !gym.activo }">
              <td class="px-4 py-3">
                <div class="flex items-center gap-3">
                  <img v-if="gym.logoUrl" :src="gym.logoUrl" alt="" class="w-10 h-10 rounded object-cover bg-dark-900" />
                  <div v-else class="w-10 h-10 rounded bg-dark-900 border border-dark-700" />
                  <span class="font-medium text-white">{{ gym.nombre }}</span>
                </div>
              </td>
              <td class="px-4 py-3 text-dark-400">{{ gym.duenoNombreApellido }}</td>
              <td class="px-4 py-3">
                <span class="badge-primary !bg-blue-500/10 !text-blue-400 text-[10px]">{{ gym.moneda === 'ARS' ? 'Pesos (ARS)' : 'Dólares (USD)' }}</span>
              </td>
              <td class="px-4 py-3">
                <div class="flex items-center gap-2">
                  <span class="w-5 h-5 rounded border border-dark-700" :style="{ backgroundColor: gym.colorPrincipalHex }" />
                  <span class="text-dark-400">{{ gym.colorPrincipalHex }}</span>
                </div>
              </td>
              <td class="px-4 py-3">
                <span :class="gym.veRutinas ? 'badge-success' : 'badge-danger'">{{ gym.veRutinas ? 'Sí' : 'No' }}</span>
              </td>
              <td class="px-4 py-3">
                <span :class="gym.activo ? 'badge-success' : 'badge-danger'">{{ gym.activo ? 'Activo' : 'Inactivo' }}</span>
              </td>
              <td class="px-4 py-3 text-right">
                <div class="flex items-center justify-end gap-2">
                  <button class="btn-secondary btn-sm" @click="openEditModal(gym)">Editar</button>
                  <button class="btn-secondary btn-sm" @click="toggleGym(gym)">
                    {{ gym.activo ? 'Desactivar' : 'Activar' }}
                  </button>
                </div>
              </td>
            </tr>
          </tbody>
        </table>
      </div>
    </template>

    <AppModal v-model="showModal" :title="editingGym ? 'Editar gimnasio' : 'Crear gimnasio'" size="lg">
      <form class="grid grid-cols-1 sm:grid-cols-2 gap-4" @submit.prevent="saveGym">
        <AppInput v-model="form.nombre" label="Nombre del gimnasio" required />
        <AppInput v-model="form.duenoNombreApellido" label="Nombre y apellido del dueño" required />
        <div class="sm:col-span-2">
          <label class="label">Imagen/logo del gimnasio</label>
          <div class="flex items-center gap-4 p-3 rounded-xl bg-dark-900 border border-dark-800">
            <img
              :src="logoPreview || '/logo.png'"
              alt="Logo del gimnasio"
              class="w-14 h-14 rounded-lg object-contain bg-black border border-dark-700 shrink-0"
            />
            <div class="flex-1 min-w-0">
              <div class="flex flex-wrap items-center gap-2">
                <label class="btn-secondary btn-sm cursor-pointer inline-flex items-center gap-1.5">
                  <span>{{ compressingLogo ? 'Optimizando...' : (logoPreview ? 'Cambiar imagen' : 'Subir imagen') }}</span>
                  <input
                    type="file"
                    accept="image/*"
                    class="hidden"
                    :disabled="compressingLogo || saving"
                    @change="onLogoSelected"
                  />
                </label>
                <button
                  v-if="logoPreview"
                  type="button"
                  class="btn-secondary btn-sm text-red-400 hover:text-red-300"
                  :disabled="compressingLogo || saving"
                  @click="clearLogo"
                >
                  Quitar
                </button>
              </div>
              <p class="text-[11px] text-dark-500 mt-1.5">
                {{ logoPreview ? 'Se optimizará automáticamente al guardar.' : 'Sin imagen propia: se mostrará el logo por defecto.' }}
              </p>
            </div>
          </div>
        </div>
        <div>
          <label class="label">Color principal</label>
          <div class="flex gap-3">
            <input v-model="form.colorPrincipalHex" type="color" class="h-11 w-14 rounded bg-dark-800 border border-dark-600" />
            <input v-model="form.colorPrincipalHex" class="input" placeholder="#ff6600" required />
          </div>
        </div>
        <div>
          <label class="label">Moneda de cobro</label>
          <select v-model="form.moneda" class="input" required>
            <option value="ARS">Pesos (ARS)</option>
            <option value="USD">Dólares (USD)</option>
          </select>
        </div>
        <div class="sm:col-span-2 flex items-center justify-between p-3.5 rounded-xl bg-dark-900 border border-dark-800">
          <div>
            <label class="font-bold text-white text-sm">Ve Rutinas</label>
            <p class="text-xs text-dark-500 mt-0.5">Permite a los usuarios acceder a Ejercicios, Rutinas y Asignaciones</p>
          </div>
          <button
            type="button"
            class="relative inline-flex h-6 w-11 shrink-0 cursor-pointer rounded-full border-2 border-transparent transition-colors duration-200 focus:outline-none"
            :class="form.veRutinas ? 'bg-emerald-600' : 'bg-dark-700'"
            @click="form.veRutinas = !form.veRutinas"
          >
            <span class="inline-block h-4 w-4 rounded-full bg-white transition-transform" :class="form.veRutinas ? 'translate-x-6' : 'translate-x-1'" />
          </button>
        </div>
        <p v-if="formError" class="sm:col-span-2 text-sm text-red-400">{{ formError }}</p>
        <div class="sm:col-span-2 flex justify-end gap-3">
          <button type="button" class="btn-secondary" @click="showModal = false">Cancelar</button>
          <AppButton type="submit" :loading="saving">Guardar</AppButton>
        </div>
      </form>
    </AppModal>
  </div>
</template>

<script setup>
import { onMounted, reactive, ref } from 'vue'
import { useIsMobile } from '@/composables/useIsMobile'
import { useRouter } from 'vue-router'
import { gymsApi } from '@/api/gyms.api'
import { compressImage } from '@/utils/imageCompression'
import { useNotification } from '@/composables/useNotification'
import AppButton from '@/components/ui/AppButton.vue'
import AppInput from '@/components/ui/AppInput.vue'
import AppModal from '@/components/ui/AppModal.vue'
import LoadingSpinner from '@/components/shared/LoadingSpinner.vue'

const router = useRouter()
const { success, error: showError } = useNotification()
const { isMobile } = useIsMobile()
const gyms = ref([])
const loading = ref(false)
const saving = ref(false)
const showModal = ref(false)
const editingGym = ref(null)
const formError = ref('')
const logoFile = ref(null)
const logoPreview = ref('')
const logoRemoved = ref(false)
const compressingLogo = ref(false)
const form = reactive({ nombre: '', duenoNombreApellido: '', logoUrl: '', colorPrincipalHex: '#ff6600', moneda: 'ARS', veRutinas: true })

async function load() {
  loading.value = true
  try {
    const response = await gymsApi.getAllAdmin()
    gyms.value = response.data || []
  } catch (err) {
    showError('No se pudieron cargar los gimnasios')
  } finally {
    loading.value = false
  }
}

function revokePreviewIfBlob() {
  if (logoPreview.value && logoPreview.value.startsWith('blob:')) {
    URL.revokeObjectURL(logoPreview.value)
  }
}

function resetForm() {
  revokePreviewIfBlob()
  form.nombre = ''
  form.duenoNombreApellido = ''
  form.logoUrl = ''
  form.colorPrincipalHex = '#ff6600'
  form.moneda = 'ARS'
  form.veRutinas = true
  logoFile.value = null
  logoPreview.value = ''
  logoRemoved.value = false
  formError.value = ''
}

function openCreateModal() {
  editingGym.value = null
  resetForm()
  showModal.value = true
}

function openEditModal(gym) {
  revokePreviewIfBlob()
  editingGym.value = gym
  form.nombre = gym.nombre
  form.duenoNombreApellido = gym.duenoNombreApellido
  form.logoUrl = gym.logoUrl || ''
  form.colorPrincipalHex = gym.colorPrincipalHex
  form.moneda = gym.moneda || 'ARS'
  form.veRutinas = gym.veRutinas !== false
  logoFile.value = null
  logoPreview.value = gym.logoUrl || ''
  logoRemoved.value = false
  formError.value = ''
  showModal.value = true
}

async function onLogoSelected(event) {
  const file = event.target.files?.[0]
  event.target.value = ''
  if (!file) return

  formError.value = ''
  compressingLogo.value = true
  try {
    const compressed = await compressImage(file)
    revokePreviewIfBlob()
    logoFile.value = compressed
    logoPreview.value = URL.createObjectURL(compressed)
    logoRemoved.value = false
  } catch (err) {
    formError.value = err.message || 'No se pudo procesar la imagen'
  } finally {
    compressingLogo.value = false
  }
}

function clearLogo() {
  revokePreviewIfBlob()
  logoFile.value = null
  logoPreview.value = ''
  form.logoUrl = ''
  logoRemoved.value = true
}

async function saveGym() {
  formError.value = ''
  saving.value = true
  try {
    if (editingGym.value) {
      await gymsApi.update(editingGym.value.id, { ...form })
      if (logoFile.value) {
        await gymsApi.uploadLogo(editingGym.value.id, logoFile.value)
      } else if (logoRemoved.value) {
        await gymsApi.removeLogo(editingGym.value.id)
      }
    } else {
      const { data: created } = await gymsApi.create({ ...form, logoUrl: null })
      if (logoFile.value && created?.id) {
        await gymsApi.uploadLogo(created.id, logoFile.value)
      }
    }
    revokePreviewIfBlob()
    success('Gimnasio guardado')
    showModal.value = false
    await load()
  } catch (err) {
    formError.value = err.response?.data?.error || 'No se pudo guardar el gimnasio'
  } finally {
    saving.value = false
  }
}

async function toggleGym(gym) {
  try {
    await gymsApi.toggleStatus(gym.id)
    success(gym.activo ? 'Gimnasio desactivado' : 'Gimnasio activado')
    await load()
  } catch (err) {
    showError(err.response?.data?.error || 'No se pudo cambiar el estado')
  }
}

onMounted(load)
</script>
