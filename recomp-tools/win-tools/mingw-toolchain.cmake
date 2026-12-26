# MinGW-w64 toolchain (clang + libc++ + lld) for Fairytale Fights Recomp.
# Used when the game is built without Visual Studio / Windows SDK.
# Layout:
#   <this folder>/clang      clang, clang++, lld, llvm-ar, compiler-rt builtins
#   <this folder>/mingw      MinGW-w64 headers/libs, libc++/libunwind, DirectX-Headers

get_filename_component(_mm_root "${CMAKE_CURRENT_LIST_DIR}" ABSOLUTE)

if(NOT RECOMP_LLVM_DIR)
  set(RECOMP_LLVM_DIR "${_mm_root}/clang")
endif()
if(NOT RECOMP_MINGW_DIR)
  set(RECOMP_MINGW_DIR "${_mm_root}/mingw")
endif()
file(TO_CMAKE_PATH "${RECOMP_LLVM_DIR}" RECOMP_LLVM_DIR)
file(TO_CMAKE_PATH "${RECOMP_MINGW_DIR}" RECOMP_MINGW_DIR)
set(RECOMP_LLVM_DIR "${RECOMP_LLVM_DIR}" CACHE PATH "LLVM (clang, lld, llvm-ar)")
set(RECOMP_MINGW_DIR "${RECOMP_MINGW_DIR}" CACHE PATH "MinGW-w64 sysroot")
list(APPEND CMAKE_TRY_COMPILE_PLATFORM_VARIABLES RECOMP_LLVM_DIR RECOMP_MINGW_DIR)

if(CMAKE_HOST_WIN32)
  set(_mm_exe ".exe")
else()
  set(_mm_exe "")
endif()
set(_mm_bin "${RECOMP_LLVM_DIR}/bin")

if(NOT CMAKE_HOST_WIN32)
  set(CMAKE_SYSTEM_NAME Windows)
  set(CMAKE_SYSTEM_PROCESSOR x86_64)
endif()

set(CMAKE_C_COMPILER "${_mm_bin}/clang${_mm_exe}")
set(CMAKE_CXX_COMPILER "${_mm_bin}/clang++${_mm_exe}")
set(CMAKE_ASM_COMPILER "${_mm_bin}/clang${_mm_exe}")
set(CMAKE_C_COMPILER_TARGET x86_64-w64-mingw32)
set(CMAKE_CXX_COMPILER_TARGET x86_64-w64-mingw32)
set(CMAKE_ASM_COMPILER_TARGET x86_64-w64-mingw32)
set(CMAKE_SYSROOT "${RECOMP_MINGW_DIR}")
set(CMAKE_AR "${_mm_bin}/llvm-ar${_mm_exe}" CACHE FILEPATH "" FORCE)
set(CMAKE_RANLIB "${_mm_bin}/llvm-ranlib${_mm_exe}" CACHE FILEPATH "" FORCE)
if(EXISTS "${_mm_bin}/llvm-windres${_mm_exe}")
  set(CMAKE_RC_COMPILER "${_mm_bin}/llvm-windres${_mm_exe}" CACHE FILEPATH "" FORCE)
endif()

# DirectX-Headers (MIT) instead of MinGW-w64's older D3D12 headers.
set(_mm_dx "")
if(EXISTS "${RECOMP_MINGW_DIR}/directx/d3d12.h")
  set(_mm_dx "-isystem \"${RECOMP_MINGW_DIR}/directx\"")
endif()

set(RECOMP_MINGW_FLAGS "-march=x86-64-v2" CACHE STRING "Extra compile flags for the MinGW build")
list(APPEND CMAKE_TRY_COMPILE_PLATFORM_VARIABLES RECOMP_MINGW_FLAGS)

# -fms-extensions: the recompiled code uses __try / __except (Windows SEH).
# libc++ is the C++ library; ReXGlue's rexcxx.dll provides it at run time.
set(CMAKE_C_FLAGS_INIT "-fms-extensions ${_mm_dx} ${RECOMP_MINGW_FLAGS}")
set(CMAKE_CXX_FLAGS_INIT "-stdlib=libc++ -fms-extensions ${_mm_dx} ${RECOMP_MINGW_FLAGS}")
set(CMAKE_ASM_FLAGS_INIT "${RECOMP_MINGW_FLAGS}")

set(_mm_link "-fuse-ld=lld -stdlib=libc++ -rtlib=compiler-rt -unwindlib=libunwind -static-libstdc++ -static-libgcc -Wl,--gc-sections ${RECOMP_MINGW_FLAGS}")
set(CMAKE_EXE_LINKER_FLAGS_INIT "${_mm_link}")
set(CMAKE_SHARED_LINKER_FLAGS_INIT "${_mm_link}")
set(CMAKE_MODULE_LINKER_FLAGS_INIT "${_mm_link}")

set(CMAKE_FIND_ROOT_PATH "${RECOMP_MINGW_DIR}")
set(CMAKE_FIND_ROOT_PATH_MODE_PROGRAM NEVER)
set(CMAKE_FIND_ROOT_PATH_MODE_LIBRARY ONLY)
set(CMAKE_FIND_ROOT_PATH_MODE_INCLUDE ONLY)
set(CMAKE_FIND_ROOT_PATH_MODE_PACKAGE BOTH)
