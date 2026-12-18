<template>
  <div class="animate-fade-in flex-1 flex flex-col h-full">
    <div
      v-if="authStore.hasRole('Terminal') || isTerminalRoute"
      class="flex-1 flex flex-col items-center w-full relative transition-all duration-300"
      :class="terminalMessage && !terminalLoading ? 'pt-6 sm:pt-8' : 'justify-center pb-12 sm:pb-16'"
      @click.once="requestAutoFullscreen"
      @pointerdown="focusTerminalInput"
    >
      <!-- Header -->
      <div class="w-full max-w-3xl text-center mb-5 sm:mb-6 px-4">
        <div
          class="inline-flex items-center justify-center mb-6 sm:mb-7 rounded-2xl overflow-hidden transition-all duration-300"
          :style="{ boxShadow: `0 12px 48px ${terminalBrandColor}33, 0 0 0 1px rgba(255,255,255,0.08)` }"
        >
          <img
            :src="terminalLogoUrl"
            :alt="authStore.selectedGym?.nombre || authStore.user?.gymNombre || 'Logo del gimnasio'"
            class="max-h-28 sm:max-h-36 max-w-xs sm:max-w-sm w-auto h-auto block"
          />
        </div>

        <h2 class="text-2xl sm:text-3xl font-black tracking-wide text-white">Ingresá tu DNI</h2>

        <p class="text-base sm:text-lg text-dark-500 mt-2">
          Escaneá o escribí y presioná
          <span class="font-black text-white">ENTER</span>
        </p>
      </div>

      <!-- Input DNI — estilo original con glow naranja -->
      <div class="w-full max-w-3xl px-4">
        <form @submit.prevent="registrarIngreso">
          <div
            class="flex items-center gap-3 sm:gap-4 px-4 py-4 sm:px-6 sm:py-5 rounded-2xl border-2 bg-[#0a0a0a]/80 backdrop-blur-md transition-all duration-300"
            :class="inputFocused ? 'border-primary-500 shadow-[0_0_0_4px_rgba(255,108,19,0.12),0_0_40px_rgba(255,108,19,0.18)]' : 'border-dark-800/70'"
          >
            <svg
              class="w-7 h-7 sm:w-9 sm:h-9 flex-shrink-0 transition-colors duration-300"
              :class="inputFocused ? 'text-primary-500/70' : 'text-dark-700'"
              fill="none"
              viewBox="0 0 24 24"
              stroke="currentColor"
              stroke-width="1.5"
            >
              <path
                stroke-linecap="round"
                stroke-linejoin="round"
                d="M15 9h3.75M15 12h3.75M15 15h3.75M4.5 19.5h15a2.25 2.25 0 002.25-2.25V6.75A2.25 2.25 0 0019.5 4.5h-15a2.25 2.25 0 00-2.25 2.25v10.5A2.25 2.25 0 004.5 19.5zm6-10.125a1.875 1.875 0 11-3.75 0 1.875 1.875 0 013.75 0zm1.294 6.336a6.721 6.721 0 01-3.17.789 6.721 6.721 0 01-3.168-.789 3.376 3.376 0 016.338 0z"
              />
            </svg>
            <input
              ref="dniInput"
              v-model="terminalDni"
              type="text"
              inputmode="numeric"
              pattern="[0-9]*"
              class="w-full bg-transparent border-none text-white text-3xl sm:text-5xl font-black text-center tracking-[0.18em] focus:ring-0 focus:outline-none placeholder-dark-800 p-0"
              placeholder="00000000"
              autocomplete="off"
              @focus="inputFocused = true"
              @blur="inputFocused = false"
              @keydown="handleTerminalKey"
              @keyup="handleTerminalKey"
            />
          </div>
          <button type="submit" class="hidden" :disabled="terminalLoading || !terminalDni.trim()"></button>
        </form>

        <!-- Tip / Loading -->
        <div class="flex items-center justify-center gap-2 mt-4 sm:mt-5">
          <template v-if="terminalLoading">
            <span class="w-5 h-5 border-2 border-primary-500/40 border-t-primary-500 rounded-full animate-spin"></span>
            <span class="text-sm sm:text-base font-bold uppercase tracking-widest text-dark-500"> Verificando... </span>
          </template>

          <template v-else>
            <svg class="w-5 h-5 sm:w-6 sm:h-6 text-dark-600" fill="none" viewBox="0 0 24 24" stroke="currentColor" stroke-width="2">
              <path stroke-linecap="round" stroke-linejoin="round" d="M3 10h18M7 15h1m4 0h1m-7 4h12a3 3 0 003-3V8a3 3 0 00-3-3H6a3 3 0 00-3 3v8a3 3 0 003 3z" />
            </svg>

            <span class="text-sm sm:text-base text-dark-500 tracking-wide"> Presioná <span class="font-black text-primary-500">ENTER</span> para validar </span>
          </template>
        </div>
      </div>

      <!-- Result Cards -->
      <div class="w-full max-w-3xl px-4 mt-5">
        <Transition name="fade-slide">
          <div v-if="terminalMessage && !terminalLoading" :key="terminalMessage" class="animate-fade-in">
            <!-- SUCCESS: Acceso autorizado (membresía vigente) -->
            <div v-if="terminalSuccess && terminalData && terminalData.diasRestantes > 7" class="terminal-result-success rounded-2xl overflow-hidden">
              <div class="h-1 w-full bg-gradient-to-r from-emerald-500 to-emerald-400"></div>
              <div class="p-5 sm:p-6">
                <div class="flex items-center gap-3 mb-4">
                  <div class="w-10 h-10 rounded-full bg-emerald-500/20 flex items-center justify-center flex-shrink-0">
                    <svg class="w-5 h-5 text-emerald-400" fill="none" viewBox="0 0 24 24" stroke="currentColor" stroke-width="2.5">
                      <path stroke-linecap="round" stroke-linejoin="round" d="M4.5 12.75l6 6 9-13.5" />
                    </svg>
                  </div>
                  <div>
                    <p class="text-[10px] font-black uppercase tracking-[0.2em] text-emerald-500">Acceso autorizado</p>
                    <h3 class="text-lg sm:text-xl font-black text-white leading-tight">{{ terminalData.nombre }}</h3>
                  </div>
                </div>
                <div class="grid grid-cols-3 gap-3">
                  <div class="terminal-stat-box">
                    <p class="terminal-stat-label">Ingreso</p>
                    <p class="terminal-stat-value text-primary-500">{{ terminalData.hora }}</p>
                  </div>
                  <div class="terminal-stat-box">
                    <p class="terminal-stat-label">Membresía</p>
                    <p class="terminal-stat-value text-white text-xs sm:text-sm truncate">{{ terminalData.tipoMembresia }}</p>
                  </div>
                  <div class="terminal-stat-box">
                    <p class="terminal-stat-label">Vence en</p>
                    <p class="terminal-stat-value text-emerald-400">{{ terminalData.diasRestantes }} días</p>
                  </div>
                </div>
              </div>
            </div>

            <!-- WARNING: Membresía por vencer (≤7 días) -->
            <div v-else-if="terminalSuccess && terminalData && terminalData.diasRestantes <= 7" class="terminal-result-warning rounded-2xl overflow-hidden">
              <div class="h-1 w-full bg-gradient-to-r from-amber-500 to-amber-400"></div>
              <div class="p-5 sm:p-6">
                <div class="flex items-center gap-3 mb-4">
                  <div class="w-10 h-10 rounded-full bg-amber-500/20 flex items-center justify-center flex-shrink-0">
                    <svg class="w-5 h-5 text-amber-400" fill="none" viewBox="0 0 24 24" stroke="currentColor" stroke-width="2.5">
                      <path
                        stroke-linecap="round"
                        stroke-linejoin="round"
                        d="M12 9v3.75m-9.303 3.376c-.866 1.5.217 3.374 1.948 3.374h14.71c1.73 0 2.813-1.874 1.948-3.374L13.949 3.378c-.866-1.5-3.032-1.5-3.898 0L2.697 16.126zM12 15.75h.007v.008H12v-.008z"
                      />
                    </svg>
                  </div>
                  <div>
                    <p class="text-[10px] font-black uppercase tracking-[0.2em] text-amber-400">Membresía próxima a vencer</p>
                    <h3 class="text-lg sm:text-xl font-black text-white leading-tight">{{ terminalData.nombre }}</h3>
                  </div>
                </div>
                <div class="grid grid-cols-3 gap-3">
                  <div class="terminal-stat-box">
                    <p class="terminal-stat-label">Ingreso</p>
                    <p class="terminal-stat-value text-primary-500">{{ terminalData.hora }}</p>
                  </div>
                  <div class="terminal-stat-box">
                    <p class="terminal-stat-label">Membresía</p>
                    <p class="terminal-stat-value text-white text-xs sm:text-sm truncate">{{ terminalData.tipoMembresia }}</p>
                  </div>
                  <div class="terminal-stat-box">
                    <p class="terminal-stat-label">Vence en</p>
                    <p class="terminal-stat-value text-amber-400">{{ terminalData.diasRestantes }} días</p>
                  </div>
                </div>
              </div>
            </div>

            <!-- ERROR: Acceso denegado -->
            <div v-else class="terminal-result-error rounded-2xl overflow-hidden">
              <div class="h-1 w-full bg-gradient-to-r from-red-600 to-red-500"></div>
              <div class="p-5 sm:p-6">
                <div class="flex items-center gap-3">
                  <div class="w-10 h-10 rounded-full bg-red-500/20 flex items-center justify-center flex-shrink-0">
                    <svg class="w-5 h-5 text-red-400" fill="none" viewBox="0 0 24 24" stroke="currentColor" stroke-width="2.5">
                      <path stroke-linecap="round" stroke-linejoin="round" d="M6 18L18 6M6 6l12 12" />
                    </svg>
                  </div>
                  <div>
                    <p class="text-[10px] font-black uppercase tracking-[0.2em] text-red-500">Acceso denegado</p>
                    <p class="text-sm sm:text-base font-black text-white">{{ terminalMessage }}</p>
                  </div>
                </div>
              </div>
            </div>
          </div>
        </Transition>
      </div>

      <!-- Footer status -->
      <div class="absolute bottom-4 left-0 right-0 flex items-center justify-center gap-2 text-[10px] text-dark-600 tracking-wider">
        <span class="w-1.5 h-1.5 rounded-full bg-emerald-500 animate-pulse flex-shrink-0"></span>
        Sistema en línea &bull; {{ terminalName }}
      </div>
    </div>

    <template v-else>
      <div class="mb-4 flex flex-col sm:flex-row sm:items-center sm:justify-between gap-4">
        <div>
          <h1 class="page-title">Bienvenido, {{ user?.nombre }}</h1>
          <p class="page-subtitle">{{ greetingMessage }}</p>
        </div>
        <div v-if="authStore.hasRole('Administrativo', 'Superusuario')">
          <a
            href="/terminal"
            target="_blank"
            class="px-4 py-2 rounded-xl bg-primary-500 hover:bg-primary-600 text-xs font-black text-white uppercase transition-colors flex items-center gap-2"
          >
            <svg class="w-4 h-4" fill="none" viewBox="0 0 24 24" stroke="currentColor">
              <path
                stroke-linecap="round"
                stroke-linejoin="round"
                stroke-width="2"
                d="M10 6H6a2 2 0 00-2 2v10a2 2 0 002 2h10a2 2 0 002-2v-4M14 4h6m0 0v6m0-6L10 14"
              />
            </svg>
            Abrir Terminal
          </a>
        </div>
      </div>

      <div v-if="authStore.hasRole('Profesor', 'Superusuario', 'Administrativo')" class="mb-4">
        <h2 class="text-sm font-bold text-dark-500 uppercase tracking-[0.2em] mb-2 ml-1">Accesos Rápidos</h2>
        <div class="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-4">
          <router-link
            to="/users?create=true&role=Alumno"
            class="group flex items-center p-4 rounded-2xl bg-dark-900/40 border border-dark-800/50 hover:bg-dark-800/60 hover:border-primary-500/30 transition-all duration-300"
          >
            <div class="w-10 h-10 rounded-xl bg-blue-500/10 text-blue-500 flex items-center justify-center mr-4">
              <svg class="w-5 h-5" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                <path
                  stroke-linecap="round"
                  stroke-linejoin="round"
                  stroke-width="2"
                  d="M12 12a4 4 0 100-8 4 4 0 000 8zm0 2c-4.418 0-8 1.79-8 4v2h16v-2c0-2.21-3.582-4-8-4z"
                />
              </svg>
            </div>

            <div>
              <h3 class="text-sm font-bold text-white">Nuevo Alumno</h3>
              <p class="text-xs text-dark-500">Carga de información</p>
            </div>
          </router-link>

          <router-link
            v-if="authStore.hasRole('Superusuario', 'Administrativo')"
            to="/memberships"
            class="group flex items-center p-4 rounded-2xl bg-dark-900/40 border border-dark-800/50 hover:bg-dark-800/60 hover:border-primary-500/30 transition-all duration-300"
          >
            <div class="w-10 h-10 rounded-xl bg-amber-500/10 text-amber-500 flex items-center justify-center mr-4">
              <svg class="w-5 h-5" fill="none" viewBox="0 0 24 24" stroke="currentColor" stroke-width="2">
                <path
                  stroke-linecap="round"
                  stroke-linejoin="round"
                  d="M15 9h3.75M15 12h3.75M15 15h3.75M4.5 19.5h15a2.25 2.25 0 002.25-2.25V6.75A2.25 2.25 0 0019.5 4.5h-15a2.25 2.25 0 00-2.25 2.25v10.5A2.25 2.25 0 004.5 19.5zm6-10.125a1.875 1.875 0 11-3.75 0 1.875 1.875 0 013.75 0zm1.294 6.336a6.721 6.721 0 01-3.17.789 6.721 6.721 0 01-3.168-.789 3.376 3.376 0 016.338 0z"
                />
              </svg>
            </div>
            <div>
              <h3 class="text-sm font-bold text-white">Membresías</h3>
              <p class="text-xs text-dark-500">Alumnos y pagos</p>
            </div>
          </router-link>
          <router-link
            to="/assignments"
            class="group flex items-center p-4 rounded-2xl bg-dark-900/40 border border-dark-800/50 hover:bg-dark-800/60 hover:border-primary-500/30 transition-all duration-300"
          >
            <div class="w-10 h-10 rounded-xl bg-emerald-500/10 text-emerald-500 flex items-center justify-center mr-4">
              <svg class="w-5 h-5" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 4v16m8-8H4" />
              </svg>
            </div>
            <div>
              <h3 class="text-sm font-bold text-white">Asignar Rutina</h3>
              <p class="text-xs text-dark-500">Vincular ejercicios a alumnos</p>
            </div>
          </router-link>
          <router-link
            v-if="authStore.hasRole('Superusuario', 'Administrativo')"
            to="/estadisticas/balance"
            class="group flex items-center p-4 rounded-2xl bg-dark-900/40 border border-dark-800/50 hover:bg-dark-800/60 hover:border-primary-500/30 transition-all duration-300"
          >
            <div class="w-10 h-10 rounded-xl bg-cyan-500/10 text-cyan-400 flex items-center justify-center mr-4">
              <svg class="w-5 h-5" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M9 17v-6m4 6V7m4 10v-3M5 21h14" />
              </svg>
            </div>

            <div>
              <h3 class="text-sm font-bold text-white">Balance</h3>
              <p class="text-xs text-dark-500">Ingresos y egresos</p>
            </div>
          </router-link>
        </div>
      </div>

      <!-- Monitoreo en Tiempo Real (Solo Administrador y Superusuario) -->
      <div v-if="authStore.hasRole('Superusuario', 'Administrativo')" class="grid grid-cols-1 lg:grid-cols-3 gap-6 mb-4">
        <!-- Col 1 y 2: Ingresos Recientes -->
        <div class="card p-6 lg:col-span-2 flex flex-col h-[370px]">
          <div class="flex items-center justify-between mb-4">
            <div>
              <h2 class="text-sm font-bold text-white uppercase tracking-wider">Asistencia de Hoy</h2>
              <p class="text-xs text-dark-500">Ingresos recientes a través de la terminal</p>
            </div>
            <button @click="fetchIngresosHoy" class="p-2 rounded-lg text-dark-400 hover:text-white hover:bg-dark-900/60 transition-colors">
              <svg class="w-4 h-4" :class="{ 'animate-spin': loadingIngresos }" fill="none" viewBox="0 0 24 24" stroke="currentColor" stroke-width="2">
                <path
                  stroke-linecap="round"
                  stroke-linejoin="round"
                  d="M16.023 9.348h4.992v-.001M2.985 19.644v-4.992m0 0h4.992m-4.993 0 3.181 3.183a8.25 8.25 0 0 0 13.803-3.7M4.031 9.865a8.25 8.25 0 0 1 13.803-3.7l3.181 3.182m0-4.991v4.99"
                />
              </svg>
            </button>
          </div>

          <div class="flex-1 overflow-y-auto custom-scrollbar space-y-1.5">
            <div
              v-for="ingreso in ingresosHoy"
              :key="ingreso.id"
              class="flex items-center justify-between px-3 py-2 rounded-xl border border-dark-900/50 bg-dark-950/30 hover:border-primary-500/20 transition-colors"
            >
              <div class="flex items-center gap-3 min-w-0">
                <div class="flex items-center justify-center w-8 h-8 rounded-full bg-primary-500/10 text-primary-500 text-xs font-bold shrink-0">
                  {{ ingreso.alumno?.[0]?.toUpperCase() }}
                </div>

                <div class="flex items-center gap-2 min-w-0">
                  <span class="text-sm font-semibold text-white truncate">
                    {{ ingreso.alumno }}
                  </span>

                  <span class="text-[11px] px-2 py-0.5 rounded-full bg-dark-800 text-dark-400 shrink-0">
                    {{ isMobile ? abreviarPlan(ingreso.tipoMembresia) : ingreso.tipoMembresia }}
                  </span>
                </div>
              </div>

              <span class="text-xs font-semibold text-white shrink-0">
                {{ formatTime(ingreso.fechaHora) }}
              </span>
            </div>

            <div v-if="!ingresosHoy.length" class="flex items-center justify-center py-8">
              <p class="text-sm font-semibold text-dark-500">Sin ingresos registrados hoy.</p>
            </div>
          </div>
        </div>

        <div class="flex flex-col gap-4 h-[370px]">
          <!-- Card Membresías por Vencer -->
          <div class="flex-1 card p-5 flex flex-col overflow-hidden min-h-[170px]">
            <div class="flex items-center justify-between mb-3">
              <h3 class="text-xs font-bold text-white uppercase tracking-wider">Expira en <span class="text-primary-500 font-black">7 días</span></h3>
              <span class="text-[10px] text-dark-500">Próximos a renovar</span>
            </div>

            <div class="flex-1 overflow-y-auto custom-scrollbar space-y-2">
              <div
                v-for="membresia in membresiasPorVencer"
                :key="membresia.id"
                class="flex items-center justify-between p-2 rounded-xl bg-dark-950/40 border border-dark-900/60"
              >
                <div class="min-w-0">
                  <p class="text-[11px] font-black text-white truncate leading-none mb-1">{{ membresia.alumnoNombreCompleto }}</p>
                  <p class="text-[9px] text-dark-500">Vence: {{ formatDate(membresia.fechaVencimiento) }}</p>
                </div>
                <button
                  @click="openRenewModal(membresia)"
                  class="text-[9px] font-black text-primary-500 hover:text-primary-400 uppercase tracking-widest flex-shrink-0"
                >
                  Renovar
                </button>
              </div>

              <div v-if="!membresiasPorVencer.length" class="h-full flex flex-col items-center justify-center text-center py-4">
                <p class="text-[10px] text-dark-500 font-bold">No hay membresías por vencer próximamente.</p>
              </div>
            </div>
          </div>
        </div>
      </div>

      <!-- Alumnos con membresía vencida (último mes, sin membresía activa) -->
      <div v-if="authStore.hasRole('Superusuario', 'Administrativo')" class="card p-4 sm:p-6 mb-4">
        <div class="flex items-center gap-3 mb-4">
          <div class="flex-shrink-0">
            <h2 class="text-sm font-bold text-white uppercase tracking-wider">Membresías vencidas</h2>
            <p class="text-xs text-dark-500">Alumnos sin membresía activa que vencieron en el último mes</p>
          </div>
          <!-- Filtro inline — solo desktop -->
          <div v-if="!isMobile" class="flex-1 relative">
            <svg class="absolute left-3 top-1/2 -translate-y-1/2 w-3.5 h-3.5 text-dark-500 pointer-events-none" fill="none" viewBox="0 0 24 24" stroke="currentColor" stroke-width="2">
              <path stroke-linecap="round" stroke-linejoin="round" d="M21 21l-4.35-4.35M17 11A6 6 0 1 1 5 11a6 6 0 0 1 12 0z" />
            </svg>
            <input
              v-model="filtroVencidas"
              type="text"
              placeholder="Filtrar por nombre, apellido o DNI…"
              class="w-full pl-8 pr-3 py-2 text-xs bg-dark-950/60 border border-dark-800/60 rounded-xl text-white placeholder-dark-600 focus:outline-none focus:border-primary-500/60 transition-colors"
            />
          </div>
          <button type="button" class="ml-auto flex-shrink-0 p-2 rounded-lg text-dark-400 hover:text-white hover:bg-dark-900/60 transition-colors" @click="fetchDashboardSummary">
            <svg class="w-4 h-4" :class="{ 'animate-spin': loadingVencidas }" fill="none" viewBox="0 0 24 24" stroke="currentColor" stroke-width="2">
              <path
                stroke-linecap="round"
                stroke-linejoin="round"
                d="M16.023 9.348h4.992v-.001M2.985 19.644v-4.992m0 0h4.992m-4.993 0 3.181 3.183a8.25 8.25 0 0 0 13.803-3.7M4.031 9.865a8.25 8.25 0 0 1 13.803-3.7l3.181 3.182m0-4.991v4.99"
              />
            </svg>
          </button>
        </div>

        <!-- Filtro bloque — solo mobile -->
        <div v-if="isMobile" class="mb-3">
          <div class="relative">
            <svg class="absolute left-3 top-1/2 -translate-y-1/2 w-3.5 h-3.5 text-dark-500 pointer-events-none" fill="none" viewBox="0 0 24 24" stroke="currentColor" stroke-width="2">
              <path stroke-linecap="round" stroke-linejoin="round" d="M21 21l-4.35-4.35M17 11A6 6 0 1 1 5 11a6 6 0 0 1 12 0z" />
            </svg>
            <input
              v-model="filtroVencidas"
              type="text"
              placeholder="Filtrar por nombre, apellido o DNI…"
              class="w-full pl-8 pr-3 py-2 text-xs bg-dark-950/60 border border-dark-800/60 rounded-xl text-white placeholder-dark-600 focus:outline-none focus:border-primary-500/60 transition-colors"
            />
          </div>
        </div>

        <LoadingSpinner v-if="loadingVencidas" />

        <template v-else>
          <!-- Móvil: tarjetas apiladas, sin scroll horizontal -->
          <div v-if="alumnosMembresiaVencidaFiltrados.length && isMobile" class="max-h-[360px] overflow-y-auto custom-scrollbar space-y-2.5">
            <div v-for="m in alumnosMembresiaVencidaFiltrados" :key="m.id" class="flex items-center gap-3 p-3.5 rounded-2xl bg-dark-950/40 border border-dark-900/60">
              <div class="w-9 h-9 rounded-full bg-red-500/10 text-red-400 flex items-center justify-center text-xs font-black flex-shrink-0">
                {{ m.alumnoNombreCompleto?.charAt(0)?.toUpperCase() }}
              </div>
              <div class="min-w-0 flex-1">
                <p class="text-xs font-black text-white truncate leading-none mb-1">{{ m.alumnoNombreCompleto }}</p>
                <p class="text-[10px] text-dark-500 truncate">{{ m.planNombre }} · venció {{ formatDate(m.fechaVencimiento) }}</p>
                <p class="text-[9px] text-dark-600 mt-0.5">Hace {{ diasDesdeVencimiento(m.fechaVencimiento) }} días</p>
              </div>
              <div class="flex items-center gap-1 flex-shrink-0">
                <a
                  v-if="m.whatsappUrl"
                  :href="m.whatsappUrl"
                  target="_blank"
                  rel="noopener noreferrer"
                  class="p-1.5 rounded-lg text-[#25D366] hover:bg-[#25D366]/10 transition-colors"
                  title="Contactar por WhatsApp"
                  aria-label="Contactar por WhatsApp"
                  @click="logWhatsappClick(m)"
                >
                  <svg class="w-4 h-4" viewBox="0 0 24 24" fill="currentColor" aria-hidden="true">
                    <path
                      d="M17.472 14.382c-.297-.149-1.758-.867-2.03-.967-.273-.099-.471-.148-.67.15-.197.297-.767.966-.94 1.164-.173.199-.347.223-.644.075-.297-.15-1.255-.463-2.39-1.475-.883-.788-1.48-1.761-1.653-2.059-.173-.297-.018-.458.13-.606.134-.133.298-.347.446-.52.149-.174.198-.298.298-.497.099-.198.05-.371-.025-.52-.075-.149-.669-1.612-.916-2.207-.242-.579-.487-.5-.669-.51-.173-.008-.371-.01-.57-.01-.198 0-.52.074-.792.372-.272.297-1.04 1.016-1.04 2.479 0 1.462 1.065 2.875 1.213 3.074.149.198 2.096 3.2 5.077 4.487.709.306 1.262.489 1.694.625.712.227 1.36.195 1.871.118.571-.085 1.758-.719 2.006-1.413.248-.694.248-1.289.173-1.413-.074-.124-.272-.198-.57-.347m-5.421 7.403h-.004a9.87 9.87 0 01-5.031-1.378l-.361-.214-3.741.982.998-3.648-.235-.374a9.86 9.86 0 01-1.51-5.26c.001-5.45 4.436-9.884 9.888-9.884 2.64 0 5.122 1.03 6.988 2.898a9.825 9.825 0 012.893 6.994c-.003 5.45-4.435 9.884-9.885 9.884m8.413-18.297A11.815 11.815 0 0012.05 0C5.495 0 .16 5.335.157 11.892c0 2.096.547 4.142 1.588 5.945L.057 24l6.305-1.654a11.882 11.882 0 005.683 1.448h.005c6.554 0 11.89-5.335 11.893-11.893a11.821 11.821 0 00-3.48-8.413z"
                    />
                  </svg>
                </a>
                <button
                  v-if="m.alumnoEmail && isValidEmail(m.alumnoEmail)"
                  type="button"
                  class="p-1.5 rounded-lg text-blue-400 hover:bg-blue-400/10 transition-colors disabled:opacity-50 inline-flex"
                  :disabled="sendingEmail[m.id]"
                  @click="sendExpirationEmail(m)"
                  title="Enviar correo de vencimiento"
                  aria-label="Enviar correo de vencimiento"
                >
                  <svg v-if="sendingEmail[m.id]" class="w-4 h-4 animate-spin" fill="none" viewBox="0 0 24 24" stroke="currentColor" stroke-width="2">
                    <circle class="opacity-25" cx="12" cy="12" r="10" stroke="currentColor" stroke-width="4"></circle>
                    <path
                      class="opacity-75"
                      fill="currentColor"
                      d="M4 12a8 8 0 018-8V0C5.373 0 0 5.373 0 12h4zm2 5.291A7.962 7.962 0 014 12H0c0 3.042 1.135 5.824 3 7.938l3-2.647z"
                    ></path>
                  </svg>
                  <svg v-else class="w-4 h-4" fill="none" viewBox="0 0 24 24" stroke="currentColor" stroke-width="2">
                    <path
                      stroke-linecap="round"
                      stroke-linejoin="round"
                      d="M3 8l7.89 5.26a2 2 0 002.22 0L21 8M5 19h14a2 2 0 002-2V7a2 2 0 00-2-2H5a2 2 0 00-2 2v10a2 2 0 002 2z"
                    />
                  </svg>
                </button>
                <button
                  type="button"
                  class="p-1.5 rounded-lg text-primary-500 hover:bg-primary-500/10 transition-colors inline-flex"
                  @click="openRenewModal(m)"
                  title="Renovar"
                  aria-label="Renovar"
                >
                  <svg class="w-4 h-4" fill="none" viewBox="0 0 24 24" stroke="currentColor" stroke-width="2.5">
                    <path
                      stroke-linecap="round"
                      stroke-linejoin="round"
                      d="M16.023 9.348h4.992v-.001M2.985 19.644v-4.992m0 0h4.992m-4.993 0l3.181 3.183a8.25 8.25 0 0013.803-3.7M4.031 9.865a8.25 8.25 0 0113.803-3.7l3.181 3.182m0-4.991v4.99"
                    />
                  </svg>
                </button>
              </div>
            </div>
          </div>

          <!-- Escritorio: tabla -->
          <div v-else-if="alumnosMembresiaVencidaFiltrados.length" class="table-container max-h-[360px] overflow-y-auto custom-scrollbar">
            <table class="table">
              <thead class="sticky top-0 z-20" style="background: #050505; opacity: 1">
                <tr>
                  <th>Alumno</th>
                  <th>Dni</th>
                  <th>Plan</th>
                  <th>Vencimiento</th>
                  <th>Días</th>
                  <th class="text-right">Acciones</th>
                </tr>
              </thead>
              <tbody>
                <tr v-for="m in alumnosMembresiaVencidaFiltrados" :key="m.id">
                  <td class="font-medium text-white">{{ m.alumnoNombreCompleto }}</td>
                  <td class="font-medium text-white">{{ m.alumnoDni }}</td>
                  <td>{{ m.planNombre }}</td>
                  <td>{{ formatDate(m.fechaVencimiento) }}</td>
                  <td class="text-dark-400">{{ diasDesdeVencimiento(m.fechaVencimiento) }}</td>
                  <td class="text-right">
                    <div class="flex items-center justify-end gap-2">
                      <a
                        v-if="m.whatsappUrl"
                        :href="m.whatsappUrl"
                        target="_blank"
                        rel="noopener noreferrer"
                        class="p-1.5 rounded-lg text-[#25D366] hover:bg-[#25D366]/10 transition-colors inline-flex"
                        title="Contactar por WhatsApp"
                        aria-label="Contactar por WhatsApp"
                        @click="logWhatsappClick(m)"
                      >
                        <svg class="w-4 h-4" viewBox="0 0 24 24" fill="currentColor" aria-hidden="true">
                          <path
                            d="M17.472 14.382c-.297-.149-1.758-.867-2.03-.967-.273-.099-.471-.148-.67.15-.197.297-.767.966-.94 1.164-.173.199-.347.223-.644.075-.297-.15-1.255-.463-2.39-1.475-.883-.788-1.48-1.761-1.653-2.059-.173-.297-.018-.458.13-.606.134-.133.298-.347.446-.52.149-.174.198-.298.298-.497.099-.198.05-.371-.025-.52-.075-.149-.669-1.612-.916-2.207-.242-.579-.487-.5-.669-.51-.173-.008-.371-.01-.57-.01-.198 0-.52.074-.792.372-.272.297-1.04 1.016-1.04 2.479 0 1.462 1.065 2.875 1.213 3.074.149.198 2.096 3.2 5.077 4.487.709.306 1.262.489 1.694.625.712.227 1.36.195 1.871.118.571-.085 1.758-.719 2.006-1.413.248-.694.248-1.289.173-1.413-.074-.124-.272-.198-.57-.347m-5.421 7.403h-.004a9.87 9.87 0 01-5.031-1.378l-.361-.214-3.741.982.998-3.648-.235-.374a9.86 9.86 0 01-1.51-5.26c.001-5.45 4.436-9.884 9.888-9.884 2.64 0 5.122 1.03 6.988 2.898a9.825 9.825 0 012.893 6.994c-.003 5.45-4.435 9.884-9.885 9.884m8.413-18.297A11.815 11.815 0 0012.05 0C5.495 0 .16 5.335.157 11.892c0 2.096.547 4.142 1.588 5.945L.057 24l6.305-1.654a11.882 11.882 0 005.683 1.448h.005c6.554 0 11.89-5.335 11.893-11.893a11.821 11.821 0 00-3.48-8.413z"
                          />
                        </svg>
                      </a>
                      <button
                        v-if="m.alumnoEmail && isValidEmail(m.alumnoEmail)"
                        type="button"
                        class="p-1.5 rounded-lg text-blue-400 hover:bg-blue-400/10 transition-colors disabled:opacity-50 inline-flex"
                        :disabled="sendingEmail[m.id]"
                        @click="sendExpirationEmail(m)"
                        title="Enviar correo de vencimiento"
                        aria-label="Enviar correo de vencimiento"
                      >
                        <svg v-if="sendingEmail[m.id]" class="w-4 h-4 animate-spin" fill="none" viewBox="0 0 24 24" stroke="currentColor" stroke-width="2">
                          <circle class="opacity-25" cx="12" cy="12" r="10" stroke="currentColor" stroke-width="4"></circle>
                          <path
                            class="opacity-75"
                            fill="currentColor"
                            d="M4 12a8 8 0 018-8V0C5.373 0 0 5.373 0 12h4zm2 5.291A7.962 7.962 0 014 12H0c0 3.042 1.135 5.824 3 7.938l3-2.647z"
                          ></path>
                        </svg>
                        <svg v-else class="w-4 h-4" fill="none" viewBox="0 0 24 24" stroke="currentColor" stroke-width="2">
                          <path
                            stroke-linecap="round"
                            stroke-linejoin="round"
                            d="M3 8l7.89 5.26a2 2 0 002.22 0L21 8M5 19h14a2 2 0 002-2V7a2 2 0 00-2-2H5a2 2 0 00-2 2v10a2 2 0 002 2z"
                          />
                        </svg>
                      </button>
                      <button
                        type="button"
                        class="text-[10px] font-black text-primary-500 hover:text-primary-400 uppercase tracking-widest"
                        @click="openRenewModal(m)"
                      >
                        Renovar
                      </button>
                    </div>
                  </td>
                </tr>
              </tbody>
            </table>
          </div>

          <div v-else class="py-8 text-center">
            <p class="text-xs text-dark-500 font-bold">
              {{ filtroVencidas ? 'No se encontraron resultados para la búsqueda.' : 'No hay alumnos con membresía vencida en el último mes.' }}
            </p>
          </div>
        </template>
      </div>

      <div v-if="authStore.hasRole('Alumno')" class="space-y-8">
        <router-link v-if="myAccess" to="/my-membership" class="card p-5 max-w-2xl block hover:border-primary-500/30 transition-colors">
          <div class="flex items-start justify-between gap-4">
            <div>
              <p class="text-xs uppercase tracking-widest text-dark-500 font-bold mb-2">Tu membresía</p>
              <span :class="accessStatusBadgeClass(myAccess.estadoAcceso)" class="text-sm px-3 py-1">{{ myAccess.estadoAcceso }}</span>
              <p v-if="myAccess.planNombre" class="text-sm text-dark-400 mt-3">{{ myAccess.planNombre }} · vence {{ formatDate(myAccess.fechaVencimiento) }}</p>
            </div>
          </div>
        </router-link>

        <!-- Sección de Rutinas (Solo si el gimnasio lo permite) -->
        <div v-if="veRutinas" class="max-w-2xl space-y-4">
          <h2 class="text-sm font-bold text-dark-500 uppercase tracking-[0.2em] ml-1">Tus Rutinas de Entrenamiento</h2>

          <!-- Si tiene membresía activa y tiene rutinas asignadas -->
          <div v-if="myAccess?.estadoAcceso === 'Activo' && myRoutines.length > 0" class="grid grid-cols-1 gap-3">
            <router-link
              v-for="rutina in myRoutines"
              :key="rutina.id"
              to="/my-routines"
              class="group flex items-center justify-between p-5 rounded-2xl bg-dark-900/40 border border-dark-800/50 hover:bg-dark-800/60 hover:border-primary-500/30 transition-all duration-300"
            >
              <div class="flex items-center gap-4">
                <div class="w-12 h-12 rounded-xl bg-primary-500/10 text-primary-500 flex items-center justify-center text-xl">🏋️</div>
                <div>
                  <h3 class="text-sm font-bold text-white group-hover:text-primary-500 transition-colors">{{ rutina.nombre }}</h3>
                  <p class="text-xs text-dark-500 mt-1">Prof: {{ rutina.profesorNombre }}</p>
                </div>
              </div>
              <svg
                class="w-5 h-5 text-dark-500 group-hover:text-primary-500 transition-colors"
                fill="none"
                viewBox="0 0 24 24"
                stroke="currentColor"
                stroke-width="2"
              >
                <path stroke-linecap="round" stroke-linejoin="round" d="M9 5l7 7-7 7" />
              </svg>
            </router-link>
          </div>

          <!-- Si tiene membresía activa pero no tiene rutinas asignadas -->
          <div
            v-else-if="myAccess?.estadoAcceso === 'Activo' && myRoutines.length === 0"
            class="p-5 rounded-2xl border border-amber-500/20 bg-amber-500/5 text-amber-400 flex flex-col sm:flex-row items-center gap-4"
          >
            <div class="w-10 h-10 rounded-full bg-amber-500/10 text-amber-500 flex items-center justify-center text-lg flex-shrink-0">⚠️</div>
            <div>
              <p class="text-sm font-bold">No tenés rutinas de entrenamiento asignadas</p>
              <p class="text-xs text-dark-400 mt-0.5">Pedile a tu profesor que te asigne una rutina para comenzar.</p>
            </div>
          </div>
        </div>
      </div>
      <!-- Modales de Renovación y Pago -->
      <AppModal v-model="showRenewModal" title="Renovar membresía">
        <form class="space-y-4" @submit.prevent="handleRenew">
          <p class="text-sm text-dark-400">
            Alumno: <strong class="text-white">{{ renewingMembership?.alumnoNombreCompleto }} </strong> - DNI:
            <strong class="text-white">{{ renewingMembership?.alumnoDni }}</strong>
          </p>
          <label class="label">Plan:</label>
          <AppSearchSelect v-model.number="renewForm.planId" :options="planOptions" placeholder="Seleccionar plan" />
          <AppInput v-model="renewForm.fechaInicio" label="Fecha de inicio (opcional)" type="date" />
          <textarea v-model="renewForm.notas" rows="2" class="input" placeholder="Notas" />
        </form>
        <template #footer>
          <AppButton variant="secondary" @click="showRenewModal = false">Cancelar</AppButton>
          <div class="flex gap-2">
            <AppButton :loading="saving" @click="handleRenew(false)">Renovar</AppButton>
            <AppButton :loading="saving" variant="primary" @click="handleRenew(true)">Renovar y Pagar</AppButton>
          </div>
        </template>
      </AppModal>

      <AppModal v-model="showPaymentModal" title="Registrar pago">
        <form class="space-y-4" @submit.prevent="handlePaymentSubmit">
          <div class="grid grid-cols-2 gap-4">
            <AppInput v-model="paymentForm.alumnoNombre" label="Alumno" disabled />
            <AppInput v-model="paymentForm.planNombre" label="Plan" disabled />
          </div>
          <div class="grid grid-cols-2 gap-4">
            <AppInput v-model="paymentForm.monto" label="Precio" type="text" @input="onMontoInput" />
            <AppInput v-model="paymentForm.fechaPago" label="Fecha de pago" type="datetime-local" />
          </div>
          <div class="grid grid-cols-2 gap-4">
            <div>
              <label class="label">Método de pago</label>
              <AppSearchSelect v-model="paymentForm.metodoPago" :options="metodoPagoOptions" placeholder="Método de pago" />
            </div>
            <div>
              <label class="label">Estado</label>
              <AppSearchSelect v-model="paymentForm.estado" :options="paymentEstadoOptions" placeholder="Estado" />
            </div>
          </div>
          <textarea v-model="paymentForm.notas" rows="2" class="input" placeholder="Notas opcionales" />
        </form>
        <template #footer>
          <AppButton variant="secondary" @click="showPaymentModal = false">Cancelar</AppButton>
          <AppButton :loading="saving" @click="handlePaymentSubmit">Guardar Pago</AppButton>
        </template>
      </AppModal>
    </template>
  </div>
</template>

<script setup>
import { computed, nextTick, onMounted, onUnmounted, ref, reactive } from 'vue';
import { useIsMobile } from '@/composables/useIsMobile';
import { useRoute } from 'vue-router';
import { useAuthStore } from '@/stores/auth.store';
import { useRoutineStore } from '@/stores/routine.store';
import { useUserStore } from '@/stores/user.store';
import { useMembershipStore } from '@/stores/membership.store';
import { accessStatusBadgeClass, formatDate, formatCurrency, PAYMENT_ESTADOS } from '@/constants/membershipStatus';
import { ingresosApi } from '@/api/ingresos.api';
import { membershipsApi } from '@/api/memberships.api';
import AppButton from '@/components/ui/AppButton.vue';
import LoadingSpinner from '@/components/shared/LoadingSpinner.vue';
import AppInput from '@/components/ui/AppInput.vue';
import AppModal from '@/components/ui/AppModal.vue';
import AppSearchSelect from '@/components/ui/AppSearchSelect.vue';
import { useNotification } from '@/composables/useNotification';
import { buildMembresiaVencidaWhatsAppMessage, buildWhatsAppUrl } from '@/utils/whatsapp';
import { formatLocalDate, localDateTimeString } from '@/utils/date';
const { isMobile } = useIsMobile();

const route = useRoute();
const isTerminalRoute = computed(() => route.path === '/terminal');
const authStore = useAuthStore();
const routineStore = useRoutineStore();
const userStore = useUserStore();
const membershipStore = useMembershipStore();
const myAccess = computed(() => membershipStore.myAccess);
const user = computed(() => authStore.user);
const myRoutines = computed(() => routineStore.myRoutines);
const veRutinas = computed(() => authStore.user?.gymVeRutinas !== false);
const dniInput = ref(null);
const terminalDni = ref('');
const terminalLoading = ref(false);
const terminalMessage = ref('');
const terminalSuccess = ref(false);
const terminalData = ref(null);
let terminalTimeout = null;
const inputFocused = ref(false);
const terminalName = computed(() => {
  if (authStore.hasRole('Terminal')) return `Terminal · ${authStore.user?.nombre || 'Terminal'}`;
  return 'Terminal 01';
});
const terminalLogoUrl = computed(() => authStore.selectedGym?.logoUrl || authStore.user?.gymLogoUrl || '/logo.png');
const terminalBrandColor = computed(() => authStore.selectedGym?.colorPrincipalHex || authStore.user?.gymColorPrincipalHex || '#ff6600');

const ingresosHoy = ref([]);
const loadingIngresos = ref(false);
const membershipsVencidasRaw = ref([]);
const membresiasPorVencerRaw = ref([]);
const loadingDashboard = ref(false);
// Alias para los spinners individuales de cada card (comparten el mismo estado)
const loadingVencidas = loadingDashboard;
const loadingPorVencer = loadingDashboard;

const greetingMessage = computed(() => {
  const role = user.value?.rol;
  if (role === 'Superusuario') return 'Panel de administracion del gimnasio';
  if (role === 'Administrativo') return 'Gestion de gimnasio, profesores y alumnos';
  if (role === 'Profesor') return 'Gestion de rutinas y alumnos';
  if (role === 'Terminal') return 'Registro de asistencia del gimnasio';
  return 'Revisa tus rutinas de entrenamiento';
});

async function registrarIngreso() {
  if (terminalLoading.value || !terminalDni.value.trim()) return;

  terminalLoading.value = true;
  terminalMessage.value = '';
  terminalData.value = null;
  if (terminalTimeout) clearTimeout(terminalTimeout);

  try {
    const { data } = await ingresosApi.registrar(terminalDni.value);
    terminalSuccess.value = true;

    const fechaHora = new Date(data.fechaHora);
    const vencimiento = new Date(data.fechaVencimiento);
    const diasRestantes = Math.max(0, Math.ceil((vencimiento - new Date()) / (1000 * 3600 * 24)));

    terminalData.value = {
      nombre: data.alumnoNombreCompleto,
      tipoMembresia: data.tipoMembresia,
      paseLibre: data.paseLibre,
      hora: fechaHora.toLocaleTimeString('es-AR', { hour: '2-digit', minute: '2-digit', second: '2-digit', hour12: false }),
      fecha: fechaHora.toLocaleDateString('es-AR', { day: '2-digit', month: '2-digit', year: 'numeric' }),
      diasRestantes,
    };

    terminalMessage.value = 'ACCESO AUTORIZADO';
    terminalDni.value = '';

    // Refrescar ingresos recientes tras ingreso exitoso en terminal
    if (authStore.hasRole('Superusuario', 'Administrativo')) {
      fetchIngresosHoy();
    }
  } catch (err) {
    terminalSuccess.value = false;
    terminalData.value = null;
    terminalMessage.value = err.response?.data?.error || 'No se pudo registrar el ingreso';
  } finally {
    terminalLoading.value = false;
    await nextTick();
    dniInput.value?.focus();

    terminalTimeout = setTimeout(() => {
      terminalMessage.value = '';
      terminalData.value = null;
    }, 10000);
  }
}

async function fetchIngresosHoy() {
  if (!authStore.hasRole('Superusuario', 'Administrativo') || loadingIngresos.value) return;
  loadingIngresos.value = true;
  try {
    const params = authStore.user?.gymId ? { gymId: authStore.user.gymId } : {};
    const { data } = await ingresosApi.getToday(params);
    ingresosHoy.value = data || [];
  } catch (err) {
    console.error(err);
  } finally {
    loadingIngresos.value = false;
  }
}

const membresiasPorVencer = computed(() => membresiasPorVencerRaw.value);

const gymNombreWhatsApp = computed(() => authStore.user?.gymNombre || authStore.selectedGym?.gymNombre || 'Gimnasio');

function buildWhatsAppUrlForMembresia(m) {
  const telefono = m.alumnoTelefono;
  if (!telefono) return null;
  const message = buildMembresiaVencidaWhatsAppMessage(m.alumnoNombreCompleto, gymNombreWhatsApp.value);
  return buildWhatsAppUrl(telefono, message);
}

function isValidEmail(email) {
  if (!email) return false;
  const re = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;
  return re.test(email);
}

// Datos ya vienen deduplicados desde el backend; solo agregamos whatsappUrl
const filtroVencidas = ref('');

const alumnosMembresiaVencida = computed(() => {
  if (!authStore.hasRole('Superusuario', 'Administrativo')) return [];
  return membershipsVencidasRaw.value.map((m) => ({
    ...m,
    whatsappUrl: buildWhatsAppUrlForMembresia(m),
  }));
});

const alumnosMembresiaVencidaFiltrados = computed(() => {
  const q = filtroVencidas.value.trim().toLowerCase();
  if (!q) return alumnosMembresiaVencida.value;
  return alumnosMembresiaVencida.value.filter(
    (m) =>
      m.alumnoNombreCompleto?.toLowerCase().includes(q) ||
      String(m.alumnoDni ?? '').includes(q),
  );
});

async function fetchDashboardSummary() {
  if (!authStore.hasRole('Superusuario', 'Administrativo') || loadingDashboard.value) return;
  loadingDashboard.value = true;
  try {
    const params = authStore.user?.gymId ? { gymId: authStore.user.gymId } : {};
    const { data } = await membershipsApi.getDashboardSummary(params);
    membresiasPorVencerRaw.value = data.porVencer || [];
    membershipsVencidasRaw.value = data.vencidas || [];
  } catch (err) {
    console.error(err);
  } finally {
    loadingDashboard.value = false;
  }
}

function diasDesdeVencimiento(fechaVencimiento) {
  const v = new Date(fechaVencimiento);
  v.setHours(0, 0, 0, 0);
  const hoy = new Date();
  hoy.setHours(0, 0, 0, 0);
  return Math.max(0, Math.floor((hoy - v) / (1000 * 60 * 60 * 24)));
}

function formatTime(val) {
  return new Date(val).toLocaleTimeString('es-AR', { hour: '2-digit', minute: '2-digit', hour12: false });
}

function requestAutoFullscreen() {
  if (!document.fullscreenElement) {
    document.documentElement.requestFullscreen().catch(() => {});
  }
}

function focusTerminalInput() {
  dniInput.value?.focus();
}

function handleTerminalKey(event) {
  const isEnter = event.key === 'Enter' || event.code === 'Enter' || event.code === 'NumpadEnter' || event.keyCode === 13 || event.which === 13;
  if (!isEnter || event.repeat) return;

  event.preventDefault();
  registrarIngreso();
}

onMounted(async () => {
  if (authStore.hasRole('Terminal') || isTerminalRoute.value) {
    await nextTick();
    focusTerminalInput();
    return;
  }

  if (authStore.hasRole('Superusuario', 'Administrativo')) {
    await Promise.allSettled([fetchIngresosHoy(), fetchDashboardSummary()]);
  } else if (authStore.hasRole('Alumno')) {
    await membershipStore.fetchMyAccess();
    if (veRutinas.value) {
      await routineStore.fetchMyRoutines();
    }
  }
});

const { success, error: showError } = useNotification();
const sendingEmail = ref({});

async function sendExpirationEmail(m) {
  if (sendingEmail.value[m.id]) return;
  sendingEmail.value[m.id] = true;
  try {
    await membershipsApi.sendExpirationEmail(m.id);
    success(`Correo enviado con éxito a ${m.alumnoNombreCompleto}`);
  } catch (err) {
    console.error(err);
    showError(err.response?.data?.error || 'Error al enviar el correo electrónico');
  } finally {
    sendingEmail.value[m.id] = false;
  }
}

function logWhatsappClick(m) {
  membershipsApi.logWhatsapp(m.id).catch(() => {});
}

const showRenewModal = ref(false);
const showPaymentModal = ref(false);
const renewingMembership = ref(null);
const saving = ref(false);

const renewForm = reactive({ planId: 0, fechaInicio: '', notas: '' });

const paymentForm = reactive({
  membresiaId: 0,
  alumnoNombre: '',
  planNombre: '',
  monto: '',
  fechaPago: '',
  metodoPago: 'Efectivo',
  estado: 'Completado',
  notas: '',
});

const activePlans = computed(() => membershipStore.plans.filter((p) => p.activo));
const planOptions = computed(() => {
  return activePlans.value.map((p) => ({
    id: p.id,
    label: `${p.nombre} (${p.duracionDias} días - ${formatCurrency(p.precio, p.moneda)})`,
  }));
});
const metodoPagoOptions = [
  { id: 'Efectivo', label: 'Efectivo' },
  { id: 'Transferencia', label: 'Transferencia' },
];
const paymentEstadoOptions = computed(() => {
  return PAYMENT_ESTADOS.map((e) => ({ id: e, label: e }));
});

async function openRenewModal(m) {
  renewingMembership.value = m;
  if (membershipStore.plans.length === 0) {
    await membershipStore.fetchPlans();
  }
  renewForm.planId = activePlans.value[0]?.id || 0;
  renewForm.fechaInicio = formatLocalDate();
  renewForm.notas = '';
  showRenewModal.value = true;
}

async function handleRenew(andPay = false) {
  saving.value = true;
  try {
    const renewed = await membershipStore.renewMembership(
      renewingMembership.value.alumnoId,
      {
        planId: renewForm.planId,
        fechaInicio: renewForm.fechaInicio || null,
        notas: renewForm.notas || null,
      },
      { refreshMemberships: false }
    );
    success('Membresía renovada');
    showRenewModal.value = false;

    await fetchDashboardSummary();

    if (andPay && renewed) {
      paymentForm.membresiaId = renewed.id;
      paymentForm.alumnoNombre = `${renewed.alumnoNombre} ${renewed.alumnoApellido}`.trim();
      paymentForm.planNombre = renewed.planNombre;
      paymentForm.monto = formatNumberWithDots(renewed.planPrecio);
      paymentForm.fechaPago = localDateTimeString();
      paymentForm.metodoPago = 'Efectivo';
      paymentForm.estado = 'Completado';
      paymentForm.notas = '';
      showPaymentModal.value = true;
    }
  } catch (err) {
    showError(err.response?.data?.error || 'Error al renovar');
  } finally {
    saving.value = false;
  }
}

async function handlePaymentSubmit() {
  saving.value = true;
  try {
    await membershipStore.createPayment({
      membresiaId: paymentForm.membresiaId,
      monto: parseFormattedNumber(paymentForm.monto),
      fechaPago: paymentForm.fechaPago,
      metodoPago: paymentForm.metodoPago,
      estado: paymentForm.estado,
      notas: paymentForm.notas || null,
    });
    success('Pago registrado');
    showPaymentModal.value = false;
  } catch (err) {
    showError(err.response?.data?.error || 'Error al guardar pago');
  } finally {
    saving.value = false;
  }
}

function formatNumberWithDots(val) {
  if (val === null || val === undefined || val === '') return '';
  let str = String(val).replace(/\./g, '');
  str = str.replace(/[^0-9,]/g, '');
  const parts = str.split(',');
  parts[0] = parts[0].replace(/\B(?=(\d{3})+(?!\d))/g, '.');
  if (parts.length > 2) {
    return parts[0] + ',' + parts.slice(1).join('');
  }
  return parts.join(',');
}

function parseFormattedNumber(val) {
  if (val === null || val === undefined || val === '') return 0;
  const clean = String(val).replace(/\./g, '').replace(/,/g, '.');
  const num = Number(clean);
  return isNaN(num) ? 0 : num;
}

function onMontoInput(event) {
  const input = event.target;
  const value = input.value;
  const formatted = formatNumberWithDots(value);

  const selectionStart = input.selectionStart;
  const oldLength = value.length;

  paymentForm.monto = formatted;
  input.value = formatted;

  nextTick(() => {
    const newLength = formatted.length;
    const diff = newLength - oldLength;
    const newCursorPos = selectionStart + diff;
    input.setSelectionRange(newCursorPos, newCursorPos);
  });
}
function abreviarPlan(texto) {
  if (!texto) return '';

  const abreviacion = texto
    .split(' ')
    .filter((palabra) => palabra.trim() !== '')
    .map((palabra) => palabra.charAt(0).toUpperCase())
    .join('');

  return abreviacion.startsWith('P') || abreviacion.startsWith('p') ? abreviacion.substring(1) : abreviacion;
}
</script>

<style scoped>
/* ==============================
   RESULT CARDS
============================== */
.terminal-result-success {
  background: rgba(4, 18, 10, 0.65);
  border: 1px solid rgba(52, 211, 153, 0.2);
  backdrop-filter: blur(16px);
  -webkit-backdrop-filter: blur(16px);
  box-shadow: 0 0 30px rgba(52, 211, 153, 0.05);
}

.terminal-result-warning {
  background: rgba(20, 14, 0, 0.65);
  border: 1px solid rgba(245, 158, 11, 0.2);
  backdrop-filter: blur(16px);
  -webkit-backdrop-filter: blur(16px);
  box-shadow: 0 0 30px rgba(245, 158, 11, 0.05);
}

.terminal-result-error {
  background: rgba(18, 4, 4, 0.65);
  border: 1px solid rgba(239, 68, 68, 0.2);
  backdrop-filter: blur(16px);
  -webkit-backdrop-filter: blur(16px);
  box-shadow: 0 0 30px rgba(239, 68, 68, 0.05);
}

/* ==============================
   STAT BOXES dentro de result cards
============================== */
.terminal-stat-box {
  background: rgba(255, 255, 255, 0.03);
  border: 1px solid rgba(255, 255, 255, 0.06);
  border-radius: 1rem;
  padding: 0.625rem 0.75rem;
  text-align: center;
}

.terminal-stat-label {
  font-size: 0.6rem;
  font-weight: 700;
  text-transform: uppercase;
  letter-spacing: 0.15em;
  color: rgba(115, 115, 115, 0.8);
  margin-bottom: 0.25rem;
}

.terminal-stat-value {
  font-size: 0.9rem;
  font-weight: 900;
  line-height: 1.2;
}

@media (min-width: 640px) {
  .terminal-stat-value {
    font-size: 1.05rem;
  }
}

/* ==============================
   TRANSITION
============================== */
.fade-slide-enter-active,
.fade-slide-leave-active {
  transition:
    opacity 0.3s ease,
    transform 0.3s ease;
}
.fade-slide-enter-from,
.fade-slide-leave-to {
  opacity: 0;
  transform: translateY(8px);
}
</style>
